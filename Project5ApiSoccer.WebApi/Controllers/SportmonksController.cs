using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project5ApiSoccer.WebApi.Context;
using Project5ApiSoccer.WebApi.Dtos.SportmonksDtos;
using Project5ApiSoccer.WebApi.Entities;
using Project5ApiSoccer.WebApi.Enums;
using System.Text.Json;

namespace Project5ApiSoccer.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SportmonksController : ControllerBase
    {
        private readonly ApiContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public SportmonksController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IWebHostEnvironment environment,
            ApiContext context)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _environment = environment;
            _context = context;
        }

        [HttpGet("CheckSeasons")]
        public async Task<IActionResult> CheckSeasons(int page = 1)
        {
            if (!_environment.IsDevelopment())
            {
                return NotFound();
            }

            if (page < 1)
            {
                return BadRequest("Sayfa numarası en az 1 olmalıdır.");
            }

            var apiKey = _configuration["Sportmonks:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return BadRequest(
                    "Sportmonks API anahtarı bulunamadı. " +
                    "WebApi projesinin User Secrets ayarını kontrol et.");
            }

            var client = _httpClientFactory.CreateClient();

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"https://api.sportmonks.com/v3/football/seasons/search/2023?include=league&page={page}");

            request.Headers.Add("Authorization", apiKey.Trim());

            using var response = await client.SendAsync(request);

            var responseBody =
                await response.Content.ReadAsStringAsync();

            return new ContentResult
            {
                StatusCode = (int)response.StatusCode,
                ContentType =
                    response.Content.Headers.ContentType?.ToString()
                    ?? "application/json",
                Content = responseBody
            };
        }

        [HttpGet("CheckTeams")]
        public async Task<IActionResult> CheckTeams(int page = 1)
        {
            if (!_environment.IsDevelopment())
            {
                return NotFound();
            }

            if (page < 1)
            {
                return BadRequest("Sayfa numarası en az 1 olmalıdır.");
            }

            var apiKey = _configuration["Sportmonks:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return BadRequest("Sportmonks API anahtarı bulunamadı.");
            }

            var client = _httpClientFactory.CreateClient();

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"https://api.sportmonks.com/v3/football/teams/seasons/21646?per_page=50&page={page}");

            request.Headers.Add("Authorization", apiKey.Trim());

            using var response = await client.SendAsync(request);

            var responseBody =
                await response.Content.ReadAsStringAsync();

            return new ContentResult
            {
                StatusCode = (int)response.StatusCode,
                ContentType =
                    response.Content.Headers.ContentType?.ToString()
                    ?? "application/json",
                Content = responseBody
            };
        }

        [HttpPost("ImportTeams")]
        public async Task<IActionResult> ImportTeams()
        {
            if (!_environment.IsDevelopment())
            {
                return NotFound();
            }

            var apiKey = _configuration["Sportmonks:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return BadRequest("Sportmonks API anahtarı bulunamadı.");
            }

            var client = _httpClientFactory.CreateClient();

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "https://api.sportmonks.com/v3/football/teams/seasons/21646?per_page=50");

            request.Headers.Add("Authorization", apiKey.Trim());

            using var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode(
                    (int)response.StatusCode,
                    "Sportmonks takım listesi alınamadı. CheckTeams ile yanıtı kontrol et.");
            }

            var jsonData = await response.Content.ReadAsStringAsync();

            var result =
                JsonSerializer.Deserialize<SportmonksTeamsResponse>(jsonData);

            if (result?.Data == null || result.Data.Count != 20)
            {
                return BadRequest(
                    "Beklenen 20 takım gelmedi. Hiçbir kayıt değiştirilmedi.");
            }

            var incomingTeams = result.Data;

            if (incomingTeams.Any(team =>
                    team.Id <= 0 || string.IsNullOrWhiteSpace(team.Name)) ||
                incomingTeams.Select(team => team.Id).Distinct().Count() != 20)
            {
                return BadRequest(
                    "Takım verilerinde eksik veya tekrarlanan kimlik var.");
            }

            var localTeams = await _context.Teams.ToListAsync();

            int added = 0;
            int matched = 0;
            int existing = 0;

            foreach (var incoming in incomingTeams)
            {
                var team = localTeams.FirstOrDefault(
                    local => local.SportmonksId == incoming.Id);

                if (team != null)
                {
                    existing++;
                }
                else
                {
                    var nameMatches = localTeams
                        .Where(local => string.Equals(
                            local.TeamName.Trim(),
                            incoming.Name.Trim(),
                            StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    if (nameMatches.Count > 1)
                    {
                        return Conflict(
                            $"{incoming.Name} için birden fazla yerel kayıt bulundu. " +
                            "Hiçbir değişiklik kaydedilmedi.");
                    }

                    team = nameMatches.SingleOrDefault();

                    if (team != null)
                    {
                        if (team.SportmonksId.HasValue)
                        {
                            return Conflict(
                                $"{incoming.Name} farklı bir Sportmonks ID’sine bağlı. " +
                                "Hiçbir değişiklik kaydedilmedi.");
                        }

                        matched++;
                    }
                    else
                    {
                        team = new Team();

                        _context.Teams.Add(team);
                        localTeams.Add(team);

                        added++;
                    }
                }

                team.SportmonksId = incoming.Id;
                team.TeamName = incoming.Name.Trim();
                team.LogoUrl = incoming.ImagePath ?? string.Empty;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Takım aktarımı tamamlandı.",
                Added = added,
                Matched = matched,
                Existing = existing,
                TotalProcessed = incomingTeams.Count
            });
        }

        [HttpGet("CheckFixtures")]
        public async Task<IActionResult> CheckFixtures()
        {
            if (!_environment.IsDevelopment())
            {
                return NotFound();
            }

            var apiKey = _configuration["Sportmonks:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return BadRequest("Sportmonks API anahtarı bulunamadı.");
            }

            var client = _httpClientFactory.CreateClient();

            var url =
                "https://api.sportmonks.com/v3/football/seasons/21646" +
                "?include=fixtures.participants;" +
                "fixtures.scores;" +
                "fixtures.round;" +
                "fixtures.venue;" +
                "fixtures.state";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);

            request.Headers.Add("Authorization", apiKey.Trim());

            using var response = await client.SendAsync(request);

            var responseBody =
                await response.Content.ReadAsStringAsync();

            return new ContentResult
            {
                StatusCode = (int)response.StatusCode,
                ContentType =
                    response.Content.Headers.ContentType?.ToString()
                    ?? "application/json",
                Content = responseBody
            };
        }

        [HttpPost("ImportFixtures")]
        public async Task<IActionResult> ImportFixtures()
        {
            if (!_environment.IsDevelopment())
            {
                return NotFound();
            }

            var apiKey = _configuration["Sportmonks:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return BadRequest("Sportmonks API anahtarı bulunamadı.");
            }

            // Bizim veritabanımızdaki hedef sezonu bul.
            var seasons = await _context.Seasons
                .Where(season => season.SeasonName == "2023/2024")
                .ToListAsync();

            if (seasons.Count != 1)
            {
                return BadRequest(
                    "Veritabanında tam olarak bir 2023/2024 sezonu bulunmalıdır.");
            }

            var localSeason = seasons[0];

            var client = _httpClientFactory.CreateClient();

            var url =
                "https://api.sportmonks.com/v3/football/seasons/21646" +
                "?include=fixtures.participants;" +
                "fixtures.scores;" +
                "fixtures.round;" +
                "fixtures.venue;" +
                "fixtures.state";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("Authorization", apiKey.Trim());

            using var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode(
                    (int)response.StatusCode,
                    "Sportmonks maç verileri alınamadı. CheckFixtures ile kontrol et.");
            }

            var jsonData = await response.Content.ReadAsStringAsync();

            var result =
                JsonSerializer.Deserialize<SportmonksSeasonResponse>(jsonData);

            if (result?.Data == null ||
                result.Data.Id != 21646 ||
                result.Data.Name != "2023/2024")
            {
                return BadRequest("Beklenen sezon verisi alınamadı.");
            }

            var incomingFixtures = result.Data.Fixtures;

            if (incomingFixtures.Count != 380 ||
                incomingFixtures.Select(f => f.Id).Distinct().Count() != 380)
            {
                return BadRequest(
                    "380 benzersiz maç bekleniyordu. Hiçbir kayıt değiştirilmedi.");
            }

            var teams = await _context.Teams
                .Where(team => team.SportmonksId.HasValue)
                .ToListAsync();

            var teamMap = teams.ToDictionary(
                team => team.SportmonksId!.Value,
                team => team.TeamId);

            var externalIds = incomingFixtures.Select(f => f.Id).ToList();

            var existingFixtures = await _context.Fixtures
                .Where(fixture =>
                    fixture.SportmonksId.HasValue &&
                    externalIds.Contains(fixture.SportmonksId.Value))
                .ToListAsync();

            var fixtureMap = existingFixtures.ToDictionary(
                fixture => fixture.SportmonksId!.Value);

            int added = 0;
            int updated = 0;

            // Skorun eksik veya birden fazla olmasını sessizce kabul etme.
            int ReadGoals(
                SportmonksFixtureDto match,
                int participantId,
                string description)
            {
                var scores = match.Scores
                    .Where(score =>
                        score.ParticipantId == participantId &&
                        score.Description == description)
                    .ToList();

                if (scores.Count != 1 ||
                    scores[0].Score?.Goals == null ||
                    scores[0].Score!.Goals!.Value < 0)
                {
                    throw new InvalidOperationException(
                        $"Maç {match.Id}: {participantId} takımı için " +
                        $"{description} skoru eksik veya geçersiz.");
                }

                return scores[0].Score!.Goals!.Value;
            }

            try
            {
                foreach (var incoming in incomingFixtures)
                {
                    if (incoming.Id <= 0 ||
                        incoming.SeasonId != 21646 ||
                        incoming.LeagueId != 8 ||
                        incoming.StateId != 5)
                    {
                        throw new InvalidOperationException(
                            $"Maç {incoming.Id}: Sezon, lig veya tamamlanma durumu beklenenden farklı.");
                    }

                    var homeTeams = incoming.Participants
                        .Where(team => team.Meta?.Location == "home")
                        .ToList();

                    var awayTeams = incoming.Participants
                        .Where(team => team.Meta?.Location == "away")
                        .ToList();

                    if (incoming.Participants.Count != 2 ||
                        homeTeams.Count != 1 ||
                        awayTeams.Count != 1)
                    {
                        throw new InvalidOperationException(
                            $"Maç {incoming.Id}: Ev sahibi/deplasman bilgisi geçersiz.");
                    }

                    int homeExternalId = homeTeams[0].Id;
                    int awayExternalId = awayTeams[0].Id;

                    if (homeExternalId == awayExternalId ||
                        !teamMap.TryGetValue(homeExternalId, out int homeTeamId) ||
                        !teamMap.TryGetValue(awayExternalId, out int awayTeamId))
                    {
                        throw new InvalidOperationException(
                            $"Maç {incoming.Id}: Takımlar yerel kayıtlarla eşleştirilemedi.");
                    }

                    if (!int.TryParse(incoming.Round?.Name, out int weekNumber) ||
                        weekNumber < 1 || weekNumber > 38)
                    {
                        throw new InvalidOperationException(
                            $"Maç {incoming.Id}: Hafta bilgisi geçersiz.");
                    }

                    if (!incoming.StartingAtTimestamp.HasValue ||
                        string.IsNullOrWhiteSpace(incoming.Venue?.Name))
                    {
                        throw new InvalidOperationException(
                            $"Maç {incoming.Id}: Tarih veya stadyum eksik.");
                    }

                    int homeHalf = ReadGoals(incoming, homeExternalId, "1ST_HALF");
                    int awayHalf = ReadGoals(incoming, awayExternalId, "1ST_HALF");
                    int homeFull = ReadGoals(incoming, homeExternalId, "CURRENT");
                    int awayFull = ReadGoals(incoming, awayExternalId, "CURRENT");

                    // Bu projede maç saatlerini Türkiye saatiyle saklıyoruz.
                    var matchDate = DateTimeOffset
                        .FromUnixTimeSeconds(incoming.StartingAtTimestamp.Value)
                        .ToOffset(TimeSpan.FromHours(3))
                        .DateTime;

                    if (!fixtureMap.TryGetValue(incoming.Id, out var fixture))
                    {
                        fixture = new Fixture
                        {
                            SportmonksId = incoming.Id
                        };

                        _context.Fixtures.Add(fixture);
                        added++;
                    }
                    else
                    {
                        if (fixture.SeasonId != localSeason.SeasonId)
                        {
                            throw new InvalidOperationException(
                                $"Maç {incoming.Id}: Mevcut kayıt farklı bir sezona bağlı.");
                        }

                        updated++;
                    }

                    fixture.SeasonId = localSeason.SeasonId;
                    fixture.WeekNumber = weekNumber;

                    fixture.HomeTeamId = homeTeamId;
                    fixture.AwayTeamId = awayTeamId;

                    fixture.HomeHalfTimeScore = homeHalf;
                    fixture.AwayHalfTimeScore = awayHalf;
                    fixture.HomeFullTimeScore = homeFull;
                    fixture.AwayFullTimeScore = awayFull;

                    fixture.MatchDate = matchDate;
                    fixture.StadiumName = incoming.Venue!.Name;
                    fixture.ImageUrl = incoming.Venue.ImagePath ?? string.Empty;
                    fixture.Status = MatchStatus.Completed;
                }
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(new
                {
                    Message = "Aktarım durduruldu. Hiçbir değişiklik kaydedilmedi.",
                    Detail = exception.Message
                });
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "2023/2024 maçları aktarıldı.",
                Added = added,
                Updated = updated,
                TotalProcessed = incomingFixtures.Count,
                LocalSeasonId = localSeason.SeasonId
            });
        }

        [HttpGet("CheckMatchDetail")]
        public async Task<IActionResult> CheckMatchDetail()
        {
            if (!_environment.IsDevelopment())
                return NotFound();

            var apiKey = _configuration["Sportmonks:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
                return BadRequest("Sportmonks API anahtarı bulunamadı.");

            var client = _httpClientFactory.CreateClient();

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "https://api.sportmonks.com/v3/football/fixtures/18841616" +
                "?include=events;statistics.type;participants");

            request.Headers.Add("Authorization", apiKey.Trim());

            using var response = await client.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            return new ContentResult
            {
                StatusCode = (int)response.StatusCode,
                ContentType = "application/json",
                Content = body
            };
        }
        [HttpPost("ImportCityMatchEvents")]
        public async Task<IActionResult> ImportCityMatchEvents()
        {
            if (!_environment.IsDevelopment())
                return NotFound();

            var apiKey = _configuration["Sportmonks:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
                return BadRequest("Sportmonks API anahtarı bulunamadı.");

            // Yalnızca seçtiğimiz altı maç.
            int[] sportmonksFixtureIds =
            {
        18841616, // Hafta 1: Burnley - City
        18841685, // Hafta 7: Wolves - City
        18842416, // Hafta 14: City - Tottenham
        18842488, // Hafta 21: Newcastle - City
        18842556, // Hafta 28: Liverpool - City
        18842626  // Hafta 35: Nottingham Forest - City
    };

            var fixtures = await _context.Fixtures
                .Where(f => f.SportmonksId.HasValue &&
                            sportmonksFixtureIds.Contains(f.SportmonksId.Value))
                .ToListAsync();

            if (fixtures.Count != sportmonksFixtureIds.Length)
                return BadRequest(
                    "Altı maçın tamamı yerel veritabanında bulunamadı.");

            var teams = await _context.Teams
                .Where(t => t.SportmonksId.HasValue)
                .ToDictionaryAsync(t => t.SportmonksId!.Value, t => t.TeamId);

            var client = _httpClientFactory.CreateClient();
            var preparedEvents = new List<MatchEvent>();
            var skipped = new List<string>();

            foreach (int externalFixtureId in sportmonksFixtureIds)
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Get,
                    $"https://api.sportmonks.com/v3/football/fixtures/{externalFixtureId}?include=events.type");

                request.Headers.Add("Authorization", apiKey.Trim());

                using var response = await client.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                    return StatusCode(
                        (int)response.StatusCode,
                        $"Sportmonks maç {externalFixtureId} olaylarını döndürmedi. " +
                        "Bu çalıştırmada kayıt yapılmadı.");

                using var document = JsonDocument.Parse(
                    await response.Content.ReadAsStringAsync());

                var data = document.RootElement.GetProperty("data");

                if (!data.TryGetProperty("events", out var eventArray) ||
                    eventArray.ValueKind != JsonValueKind.Array)
                {
                    return BadRequest(
                        $"Maç {externalFixtureId} için olay listesi gelmedi. " +
                        "Bu çalıştırmada kayıt yapılmadı.");
                }

                var fixture = fixtures.Single(
                    f => f.SportmonksId == externalFixtureId);

                foreach (var item in eventArray.EnumerateArray())
                {
                    int externalTeamId = item.GetProperty("participant_id").GetInt32();

                    if (!teams.TryGetValue(externalTeamId, out int localTeamId))
                    {
                        skipped.Add(
                            $"{externalFixtureId}: eşleşmeyen takım {externalTeamId}");
                        continue;
                    }

                    string? developerName = null;

                    if (item.TryGetProperty("type", out var type) &&
                        type.ValueKind == JsonValueKind.Object &&
                        type.TryGetProperty("developer_name", out var developer))
                    {
                        developerName = developer.GetString();
                    }

                    int typeId = item.GetProperty("type_id").GetInt32();

                    MatchEventType? eventType = typeId switch
                    {
                        14 => MatchEventType.Goal,
                        18 => MatchEventType.Substitution,
                        19 => MatchEventType.YellowCard,
                        20 => MatchEventType.RedCard,
                        _ => null
                    };

                    if (eventType == null)
                    {
                        skipped.Add(
                            $"{externalFixtureId}: desteklenmeyen olay türü {typeId} ({developerName})");
                        continue;
                    }

                    // Teknik direktör kartını oyuncu olayı olarak kaydetme.
                    if (item.TryGetProperty("player_id", out var playerId) &&
                        playerId.ValueKind == JsonValueKind.Null)
                    {
                        skipped.Add(
                            $"{externalFixtureId}: oyuncu ID'si olmayan olay {typeId}");
                        continue;
                    }

                    string? playerName = item.TryGetProperty("player_name", out var player)
                        ? player.GetString()
                        : null;

                    if (string.IsNullOrWhiteSpace(playerName))
                    {
                        skipped.Add(
                            $"{externalFixtureId}: oyuncu adı olmayan olay {typeId}");
                        continue;
                    }

                    int minute = item.GetProperty("minute").GetInt32();

                    int? addedMinute = null;

                    if (item.TryGetProperty("extra_minute", out var extra) &&
                        extra.ValueKind == JsonValueKind.Number)
                    {
                        addedMinute = extra.GetInt32();
                    }

                    if (minute < 1 || minute > 90 ||
                        (addedMinute.HasValue &&
                         (addedMinute.Value < 1 ||
                          (minute != 45 && minute != 90))))
                    {
                        skipped.Add(
                            $"{externalFixtureId}: desteklenmeyen dakika {minute}+{addedMinute}");
                        continue;
                    }

                    string? relatedName =
                        item.TryGetProperty("related_player_name", out var related)
                            ? related.GetString()
                            : null;

                    // Sportmonks'ta değişiklikte player_name giren,
                    // related_player_name çıkan oyuncu.
                    if (eventType == MatchEventType.Substitution &&
                        string.IsNullOrWhiteSpace(relatedName))
                    {
                        skipped.Add(
                            $"{externalFixtureId}: çıkan oyuncu adı bulunamadı");
                        continue;
                    }

                    preparedEvents.Add(new MatchEvent
                    {
                        FixtureId = fixture.FixtureId,
                        TeamId = localTeamId,
                        EventType = eventType.Value,
                        Minute = minute,
                        AddedMinute = addedMinute,
                        PlayerName = eventType == MatchEventType.Substitution
                            ? relatedName!.Trim()
                            : playerName.Trim(),
                        IncomingPlayerName =
                            eventType == MatchEventType.Substitution
                                ? playerName.Trim()
                                : null
                    });
                }
            }

            // Daha önce elle girilmiş veya aktarılmış eşleşen olayları tekrarlama.
            var localFixtureIds = fixtures.Select(f => f.FixtureId).ToArray();

            var existing = await _context.MatchEvents
                .Where(e => localFixtureIds.Contains(e.FixtureId))
                .ToListAsync();

            int added = 0;
            int duplicates = 0;

            foreach (var item in preparedEvents)
            {
                bool alreadyExists = existing.Any(e =>
                    e.FixtureId == item.FixtureId &&
                    e.TeamId == item.TeamId &&
                    e.EventType == item.EventType &&
                    e.Minute == item.Minute &&
                    e.AddedMinute == item.AddedMinute &&
                    e.PlayerName == item.PlayerName &&
                    e.IncomingPlayerName == item.IncomingPlayerName);

                if (alreadyExists)
                {
                    duplicates++;
                    continue;
                }

                _context.MatchEvents.Add(item);
                existing.Add(item);
                added++;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Seçilen altı maçın oyuncu olayları işlendi.",
                Added = added,
                DuplicatesSkipped = duplicates,
                OtherSkipped = skipped
            });
        }
    }
}