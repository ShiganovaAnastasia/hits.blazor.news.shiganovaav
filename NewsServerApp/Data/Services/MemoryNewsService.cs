using NewsServerApp.Data.Interfaces;

namespace NewsServerApp.Data.Services
{
    public class MemoryNewsService : INewsService
    {
        private static readonly List<Category> Categories =
        [
            new() { Id = 1, Name = "Технологии", Description = "Новости из мира IT и технологий", ColorClass = "bg-info", Icon = "💻" },
            new() { Id = 2, Name = "Наука", Description = "Научные открытия и исследования", ColorClass = "bg-success", Icon = "🔬" },
            new() { Id = 3, Name = "Спорт", Description = "Спортивные события и результаты", ColorClass = "bg-danger", Icon = "⚽" },
            new() { Id = 4, Name = "Культура", Description = "Искусство, кино, музыка", ColorClass = "bg-warning text-dark", Icon = "🎨" },
            new() { Id = 5, Name = "Экономика", Description = "Финансы, бизнес, рынки", ColorClass = "bg-primary", Icon = "📈" },
            new() { Id = 6, Name = "Политика", Description = "Политические новости", ColorClass = "bg-secondary", Icon = "🏛️" }
        ];

        private static readonly List<Source> Sources =
        [
            new() { Id = 1, Name = "TechNews", Url = "https://technews.example.com", Description = "Технологические новости" },
            new() { Id = 2, Name = "ScienceDaily", Url = "https://sciencedaily.example.com", Description = "Научные публикации" },
            new() { Id = 3, Name = "SportInfo", Url = "https://sportinfo.example.com", Description = "Спортивная лента" },
            new() { Id = 4, Name = "CultureHub", Url = "https://culturehub.example.com", Description = "Культурные события" },
            new() { Id = 5, Name = "BizToday", Url = "https://biztoday.example.com", Description = "Бизнес и экономика" }
        ];

        private static readonly List<Article> Articles =
        [
            new()
            {
                Id = 1,
                Title = "Искусственный интеллект меняет разработку ПО",
                Summary = "Новые инструменты на базе ИИ значительно ускоряют написание кода и тестирование.",
                Content = "Крупные компании внедряют ИИ-ассистентов для программистов. GitHub Copilot, Cursor и аналоги уже стали привычными инструментами в повседневной работе. По оценкам аналитиков, время на рутинные задачи сокращается на 30–40 %, а разработчики могут сосредоточиться на архитектуре и креативных решениях. Эксперты предупреждают: важно сохранять контроль над качеством кода и не полагаться на ИИ полностью. В ближайшие годы ожидается появление специализированных агентов, способных самостоятельно проводить code review и предлагать рефакторинг.",
                ImageUrl = "https://picsum.photos/seed/ai-code/800/450",
                PublishedDate = DateTime.Now.AddHours(-2),
                CategoryId = 1, SourceId = 1, Author = "Алексей Петров",
                ReadingTimeMinutes = 4, Views = 1840, IsFeatured = true
            },
            new()
            {
                Id = 2,
                Title = "Открыта новая экзопланета в обитаемой зоне",
                Summary = "Астрономы обнаружили планету размером с Землю на расстоянии 40 световых лет.",
                Content = "Телескоп нового поколения позволил подтвердить наличие атмосферы у экзопланеты, вращающейся вокруг красного карлика. Учёные планируют дальнейшие наблюдения для поиска биосигнатур — молекул, которые могут указывать на наличие жизни. Открытие стало возможным благодаря методу транзитной спектроскопии. Если атмосфера окажется богатой кислородом или метаном, это станет одним из самых важных астробиологических открытий десятилетия.",
                ImageUrl = "https://picsum.photos/seed/exoplanet/800/450",
                PublishedDate = DateTime.Now.AddHours(-5),
                CategoryId = 2, SourceId = 2, Author = "Мария Иванова",
                ReadingTimeMinutes = 5, Views = 2310, IsFeatured = true
            },
            new()
            {
                Id = 3,
                Title = "Сборная готовится к чемпионату: состав объявлен",
                Summary = "Тренировочный сбор завершён, главный тренер назвал 23 игрока.",
                Content = "После интенсивного сбора в Сочи тренерский штаб объявил окончательный состав национальной команды. В списке есть как проверенные ветераны, так и несколько молодых игроков, дебютирующих на крупном турнире. Ожидается напряжённая борьба в группе: соперники считаются одними из фаворитов. Болельщики уже бронируют билеты, а букмекеры обновляют коэффициенты.",
                ImageUrl = "https://picsum.photos/seed/football/800/450",
                PublishedDate = DateTime.Now.AddHours(-8),
                CategoryId = 3, SourceId = 3, Author = "Игорь Смирнов",
                ReadingTimeMinutes = 3, Views = 3120, IsFeatured = false
            },
            new()
            {
                Id = 4,
                Title = "Премьера нового фильма собрала аншлаг",
                Summary = "Картина российского режиссёра получила высокие оценки критиков.",
                Content = "В день премьеры билеты были раскуплены за несколько часов. Зрители отмечают сильную актёрскую игру, продуманный саундтрек и неожиданный финал. Критики сравнивают ленту с лучшими работами европейского авторского кино. Режиссёр уже анонсировал, что работает над сценарием продолжения. Фильм выходит в широкий прокат на следующей неделе.",
                ImageUrl = "https://picsum.photos/seed/cinema/800/450",
                PublishedDate = DateTime.Now.AddHours(-12),
                CategoryId = 4, SourceId = 4, Author = "Елена Козлова",
                ReadingTimeMinutes = 3, Views = 980, IsFeatured = false
            },
            new()
            {
                Id = 5,
                Title = "Курс рубля укрепился на фоне новостей",
                Summary = "Национальная валюта выросла к доллару и евро.",
                Content = "Аналитики связывают укрепление с улучшением торговых показателей и заявлениями регулятора. На Московской бирже рубль прибавил более процента к основным валютам. Эксперты ожидают относительной стабильности в ближайшие недели, однако предупреждают о возможных колебаниях при изменении геополитической обстановки. Инвесторы пересматривают портфели в сторону российских активов.",
                ImageUrl = "https://picsum.photos/seed/finance/800/450",
                PublishedDate = DateTime.Now.AddHours(-3),
                CategoryId = 5, SourceId = 5, Author = "Дмитрий Волков",
                ReadingTimeMinutes = 4, Views = 1560, IsFeatured = true
            },
            new()
            {
                Id = 6,
                Title = "Новый смартфон с гибким экраном представлен",
                Summary = "Производитель показал устройство следующего поколения.",
                Content = "Экран складывается без видимых складок благодаря новой полимерной подложке. Батарея держит до двух дней активного использования, а камера получила улучшенный ночной режим. Цена пока не объявлена, старт продаж ожидается весной. Конкуренты уже готовят ответы: в отрасли ожидается новая волна складных устройств.",
                ImageUrl = "https://picsum.photos/seed/phone/800/450",
                PublishedDate = DateTime.Now.AddHours(-1),
                CategoryId = 1, SourceId = 1, Author = "Анна Соколова",
                ReadingTimeMinutes = 3, Views = 2750, IsFeatured = true
            },
            new()
            {
                Id = 7,
                Title = "Учёные приблизились к созданию квантового компьютера",
                Summary = "Достигнут новый рекорд по количеству стабильных кубитов.",
                Content = "Исследовательская группа сообщила об успешной коррекции ошибок на системе из более чем 100 кубитов. Это важный шаг к практическому применению квантовых вычислений в криптографии, моделировании молекул и оптимизации. Компании уже инвестируют миллиарды в квантовые стартапы. Полностью отказоустойчивый квантовый компьютер, по прогнозам, может появиться в следующем десятилетии.",
                ImageUrl = "https://picsum.photos/seed/quantum/800/450",
                PublishedDate = DateTime.Now.AddHours(-6),
                CategoryId = 2, SourceId = 2, Author = "Сергей Николаев",
                ReadingTimeMinutes = 5, Views = 1420, IsFeatured = false
            },
            new()
            {
                Id = 8,
                Title = "Футбольный клуб объявил о громком трансфере",
                Summary = "Известный нападающий переходит в топ-клуб.",
                Content = "Сумма сделки официально не раскрывается, но источники называют цифру около 80 миллионов евро. Игрок уже прибыл на медицинское обследование и подпишет контракт в ближайшие дни. Фанаты клуба в восторге: новичок должен усилить атакующую линию перед решающими матчами сезона.",
                ImageUrl = "https://picsum.photos/seed/transfer/800/450",
                PublishedDate = DateTime.Now.AddHours(-10),
                CategoryId = 3, SourceId = 3, Author = "Павел Орлов",
                ReadingTimeMinutes = 2, Views = 4210, IsFeatured = false
            },
            new()
            {
                Id = 9,
                Title = "Выставка современного искусства открылась в Москве",
                Summary = "Работы молодых художников привлекли внимание публики.",
                Content = "Экспозиция включает инсталляции, живопись, цифровое искусство и VR-проекты. Вход свободный в первые выходные. Кураторы обещают серию встреч с авторами и мастер-классы. Выставка продлится до конца месяца и станет одной из главных культурных точек столицы этой зимой.",
                ImageUrl = "https://picsum.photos/seed/art/800/450",
                PublishedDate = DateTime.Now.AddDays(-1),
                CategoryId = 4, SourceId = 4, Author = "Ольга Морозова",
                ReadingTimeMinutes = 3, Views = 870, IsFeatured = false
            },
            new()
            {
                Id = 10,
                Title = "Центральный банк сохранил ключевую ставку",
                Summary = "Решение совпало с прогнозами большинства аналитиков.",
                Content = "Регулятор отметил снижение инфляционных рисков и стабилизацию кредитной активности. Следующее заседание запланировано через месяц. Рынок отреагировал спокойно: индексы остались почти без изменений. Экономисты ожидают осторожного смягчения политики во второй половине года.",
                ImageUrl = "https://picsum.photos/seed/bank/800/450",
                PublishedDate = DateTime.Now.AddHours(-4),
                CategoryId = 5, SourceId = 5, Author = "Виктор Лебедев",
                ReadingTimeMinutes = 4, Views = 1190, IsFeatured = false
            },
            new()
            {
                Id = 11,
                Title = "Обновление ОС вышло для всех устройств",
                Summary = "Новая версия принесла улучшенную безопасность и интерфейс.",
                Content = "Пользователи отмечают более плавную работу, новый центр уведомлений и функции для продуктивности. Обновление устанавливается автоматически. Разработчики приложений получили расширенный API для виджетов. Компания обещает ежемесячные патчи безопасности.",
                ImageUrl = "https://picsum.photos/seed/osupdate/800/450",
                PublishedDate = DateTime.Now.AddHours(-7),
                CategoryId = 1, SourceId = 1, Author = "Алексей Петров",
                ReadingTimeMinutes = 3, Views = 2030, IsFeatured = false
            },
            new()
            {
                Id = 12,
                Title = "Климатические исследования: новые данные",
                Summary = "Учёные представили отчёт о изменениях температуры.",
                Content = "Данные спутников подтверждают ускорение процессов потепления в полярных регионах. Рекомендуется усиление мер по сокращению выбросов. Международная группа авторов призывает правительства ускорить переход к возобновляемым источникам энергии. Отчёт уже обсуждается на климатических саммитах.",
                ImageUrl = "https://picsum.photos/seed/climate/800/450",
                PublishedDate = DateTime.Now.AddHours(-9),
                CategoryId = 2, SourceId = 2, Author = "Мария Иванова",
                ReadingTimeMinutes = 5, Views = 1340, IsFeatured = false
            },
            new()
            {
                Id = 13,
                Title = "Нейросети научились генерировать музыку в реальном времени",
                Summary = "Новый сервис позволяет создавать саундтреки по текстовому описанию.",
                Content = "Модель обучена на миллионах треков разных жанров. Пользователь описывает настроение, инструменты и темп — и получает готовый фрагмент за секунды. Композиторы уже используют инструмент для прототипирования. Юристы обсуждают вопросы авторских прав на сгенерированную музыку.",
                ImageUrl = "https://picsum.photos/seed/aimusic/800/450",
                PublishedDate = DateTime.Now.AddHours(-14),
                CategoryId = 1, SourceId = 1, Author = "Анна Соколова",
                ReadingTimeMinutes = 4, Views = 1680, IsFeatured = false
            },
            new()
            {
                Id = 14,
                Title = "Марафон в столице собрал рекордное число участников",
                Summary = "Более 50 тысяч человек вышли на старт городского забега.",
                Content = "Погода благоприятствовала: солнечно и безветрие. Победитель мужского зачёта обновил трассовый рекорд. Организаторы отметили высокий уровень подготовки волонтёров и медицинской службы. Следующий крупный старт — полумарафон весной.",
                ImageUrl = "https://picsum.photos/seed/marathon/800/450",
                PublishedDate = DateTime.Now.AddHours(-16),
                CategoryId = 3, SourceId = 3, Author = "Игорь Смирнов",
                ReadingTimeMinutes = 2, Views = 2560, IsFeatured = false
            },
            new()
            {
                Id = 15,
                Title = "Стартап из России привлёк раунд инвестиций",
                Summary = "Компания в сфере edtech получила 15 млн долларов.",
                Content = "Средства пойдут на расширение команды и выход на рынки СНГ. Платформа уже использует более 200 тысяч студентов. Инвесторы отметили сильную команду и понятную unit-экономику. Основатели обещают новые функции на базе ИИ для персонализации обучения.",
                ImageUrl = "https://picsum.photos/seed/startup/800/450",
                PublishedDate = DateTime.Now.AddHours(-18),
                CategoryId = 5, SourceId = 5, Author = "Дмитрий Волков",
                ReadingTimeMinutes = 3, Views = 920, IsFeatured = false
            }
        ];

        private static readonly Dictionary<string, List<int>> UserPreferences = new();
        private static readonly Dictionary<string, HashSet<int>> UserFavorites = new();

        public Task<IEnumerable<Article>> GetAllArticlesAsync()
        {
            var result = Articles
                .OrderByDescending(a => a.PublishedDate)
                .Select(a => Enrich(a))
                .ToList();
            return Task.FromResult<IEnumerable<Article>>(result);
        }

        public Task<IEnumerable<Article>> GetArticlesByCategoryAsync(int categoryId)
        {
            var result = Articles
                .Where(a => a.CategoryId == categoryId)
                .OrderByDescending(a => a.PublishedDate)
                .Select(a => Enrich(a))
                .ToList();
            return Task.FromResult<IEnumerable<Article>>(result);
        }

        public Task<IEnumerable<Article>> GetArticlesBySourceAsync(int sourceId)
        {
            var result = Articles
                .Where(a => a.SourceId == sourceId)
                .OrderByDescending(a => a.PublishedDate)
                .Select(a => Enrich(a))
                .ToList();
            return Task.FromResult<IEnumerable<Article>>(result);
        }

        public Task<IEnumerable<Article>> GetFilteredArticlesAsync(int? categoryId, int? sourceId, string? searchText, string sortBy = "date")
        {
            var query = Articles.AsEnumerable();

            if (categoryId.HasValue && categoryId.Value > 0)
                query = query.Where(a => a.CategoryId == categoryId.Value);

            if (sourceId.HasValue && sourceId.Value > 0)
                query = query.Where(a => a.SourceId == sourceId.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var text = searchText.Trim().ToLower();
                query = query.Where(a =>
                    a.Title.ToLower().Contains(text) ||
                    a.Summary.ToLower().Contains(text) ||
                    (a.Author != null && a.Author.ToLower().Contains(text)) ||
                    (a.Content != null && a.Content.ToLower().Contains(text)));
            }

            query = sortBy switch
            {
                "popular" => query.OrderByDescending(a => a.Views),
                "title" => query.OrderBy(a => a.Title),
                _ => query.OrderByDescending(a => a.PublishedDate)
            };

            var result = query.Select(a => Enrich(a)).ToList();
            return Task.FromResult<IEnumerable<Article>>(result);
        }

        public Task<IEnumerable<Article>> GetFeaturedArticlesAsync(int count = 3)
        {
            var result = Articles
                .Where(a => a.IsFeatured)
                .OrderByDescending(a => a.PublishedDate)
                .Take(count)
                .Select(a => Enrich(a))
                .ToList();
            return Task.FromResult<IEnumerable<Article>>(result);
        }

        public Task<IEnumerable<Article>> GetRelatedArticlesAsync(int articleId, int count = 3)
        {
            var current = Articles.FirstOrDefault(a => a.Id == articleId);
            if (current == null)
                return Task.FromResult(Enumerable.Empty<Article>());

            var result = Articles
                .Where(a => a.Id != articleId && a.CategoryId == current.CategoryId)
                .OrderByDescending(a => a.Views)
                .Take(count)
                .Select(a => Enrich(a))
                .ToList();
            return Task.FromResult<IEnumerable<Article>>(result);
        }

        public Task<Article?> GetArticleByIdAsync(int id)
        {
            var article = Articles.FirstOrDefault(a => a.Id == id);
            return Task.FromResult(article != null ? Enrich(article) : null);
        }

        public Task<IEnumerable<Category>> GetAllCategoriesAsync()
            => Task.FromResult<IEnumerable<Category>>(Categories);

        public Task<IEnumerable<Source>> GetAllSourcesAsync()
            => Task.FromResult<IEnumerable<Source>>(Sources);

        public Task SaveUserPreferencesAsync(string userId, List<int> preferredCategoryIds)
        {
            UserPreferences[userId] = preferredCategoryIds ?? new List<int>();
            return Task.CompletedTask;
        }

        public Task<List<int>> GetUserPreferencesAsync(string userId)
        {
            if (UserPreferences.TryGetValue(userId, out var prefs))
                return Task.FromResult(prefs);
            return Task.FromResult(new List<int>());
        }

        public Task ToggleFavoriteAsync(string userId, int articleId)
        {
            if (!UserFavorites.ContainsKey(userId))
                UserFavorites[userId] = new HashSet<int>();

            if (UserFavorites[userId].Contains(articleId))
                UserFavorites[userId].Remove(articleId);
            else
                UserFavorites[userId].Add(articleId);

            return Task.CompletedTask;
        }

        public Task<bool> IsFavoriteAsync(string userId, int articleId)
        {
            var isFav = UserFavorites.TryGetValue(userId, out var set) && set.Contains(articleId);
            return Task.FromResult(isFav);
        }

        public Task<IEnumerable<Article>> GetFavoritesAsync(string userId)
        {
            if (!UserFavorites.TryGetValue(userId, out var ids) || ids.Count == 0)
                return Task.FromResult(Enumerable.Empty<Article>());

            var result = Articles
                .Where(a => ids.Contains(a.Id))
                .OrderByDescending(a => a.PublishedDate)
                .Select(a => Enrich(a))
                .ToList();
            return Task.FromResult<IEnumerable<Article>>(result);
        }

        public Task IncrementViewsAsync(int articleId)
        {
            var article = Articles.FirstOrDefault(a => a.Id == articleId);
            if (article != null)
                article.Views++;
            return Task.CompletedTask;
        }

        private Article Enrich(Article a)
        {
            return new Article
            {
                Id = a.Id,
                Title = a.Title,
                Summary = a.Summary,
                Content = a.Content,
                ImageUrl = a.ImageUrl,
                PublishedDate = a.PublishedDate,
                CategoryId = a.CategoryId,
                SourceId = a.SourceId,
                Author = a.Author,
                ReadingTimeMinutes = a.ReadingTimeMinutes,
                Views = a.Views,
                IsFeatured = a.IsFeatured,
                Category = Categories.FirstOrDefault(c => c.Id == a.CategoryId),
                Source = Sources.FirstOrDefault(s => s.Id == a.SourceId)
            };
        }
    }
}
