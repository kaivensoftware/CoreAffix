using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CoreAffix
{
    public class LanguageItem
    {
        public string Code { get; set; } = "en";
        public string Name { get; set; } = "English";
        public string Flag { get; set; } = "🇬🇧";
        public string DisplayName => $"{Flag}  {Name}";
    }

    public class LocalizationService : INotifyPropertyChanged
    {
        public static LocalizationService Instance { get; } = new LocalizationService();

        public List<LanguageItem> AvailableLanguages { get; } = new()
        {
            new LanguageItem { Code = "en", Name = "English", Flag = "🇬🇧" },
            new LanguageItem { Code = "es", Name = "Español", Flag = "🇪🇸" },
            new LanguageItem { Code = "de", Name = "Deutsch", Flag = "🇩🇪" },
            new LanguageItem { Code = "fr", Name = "Français", Flag = "🇫🇷" },
            new LanguageItem { Code = "pt", Name = "Português", Flag = "🇧🇷" },
            new LanguageItem { Code = "ru", Name = "Русский", Flag = "🇷🇺" },
            new LanguageItem { Code = "zh", Name = "中文 (Simplified)", Flag = "🇨🇳" },
            new LanguageItem { Code = "ja", Name = "日本語", Flag = "🇯🇵" },
            new LanguageItem { Code = "ko", Name = "한국어", Flag = "🇰🇷" },
            new LanguageItem { Code = "it", Name = "Italiano", Flag = "🇮🇹" },
            new LanguageItem { Code = "tr", Name = "Türkçe", Flag = "🇹🇷" }
        };

        private string _currentLanguage = "en";

        public string CurrentLanguage
        {
            get => _currentLanguage;
            set
            {
                if (_currentLanguage == value) return;
                _currentLanguage = value;
                OnPropertyChanged(string.Empty);
            }
        }

        public string TabProcesses => Get("⚡ Processes", "⚡ Süreçler", "⚡ Procesos", "⚡ Prozesse", "⚡ Processus", "⚡ Processos", "⚡ Процессы", "⚡ 进程", "⚡ プロセス", "⚡ 프로세스", "⚡ Processi");
        public string TabProfiles => Get("📋 Saved Profiles", "📋 Kayıtlı Profiller", "📋 Perfiles Guardados", "📋 Gespeicherte Profile", "📋 Profils Enregistrés", "📋 Perfis Salvos", "📋 Сохраненные Профили", "📋 已保存配置", "📋 保存されたプロファイル", "📋 저장된 프로필", "📋 Profili Salvati");
        public string TabSettings => Get("⚙ Settings", "⚙ Ayarlar", "⚙ Configuración", "⚙ Einstellungen", "⚙ Paramètres", "⚙ Configurações", "⚙ Настройки", "⚙ 设置", "⚙ 設定", "⚙ 설정", "⚙ Impostazioni");

        public string SearchPlaceholder => Get("Search processes...", "Süreçlerde ara...", "Buscar procesos...", "Prozesse suchen...", "Rechercher des processus...", "Pesquisar processos...", "Поиск процессов...", "搜索进程...", "プロセスを検索...", "프로세스 검색...", "Cerca processi...");
        public string Refresh => Get("Refresh", "Yenile", "Actualizar", "Aktualisieren", "Actualiser", "Atualizar", "Обновить", "刷新", "更新", "새로고침", "Aggiorna");
        public string ShowSystemProcesses => Get("Show system processes", "Sistem süreçlerini göster", "Mostrar procesos del sistema", "Systemprozesse anzeigen", "Afficher les processus système", "Mostrar processos do sistema", "Показывать системные процессы", "显示系统进程", "システムプロセスを表示", "システム 프로세스 표시", "Mostra processi di sistema");

        public string ColProcess => Get("PROCESS", "SÜREÇ", "PROCESO", "PROZESS", "PROCESSUS", "PROCESSO", "ПРОЦЕСС", "进程", "プロセス", "프로세스", "PROCESSO");
        public string ColPid => Get("PID", "PID", "PID", "PID", "PID", "PID", "PID", "PID", "PID", "PID", "PID");
        public string ColPriority => Get("PRIORITY", "ÖNCELİK", "PRIORIDAD", "PRIORITÄT", "PRIORITÉ", "PRIORIDADE", "ПРИОРИТЕТ", "优先级", "優先度", "우선순위", "PRIORITÀ");
        public string ColMemory => Get("MEMORY", "BELLEK", "MEMORIA", "SPEICHER", "MÉMOIRE", "MEMÓRIA", "ПАМЯТЬ", "内存", "メモリ", "메мо리", "MEMORIA");
        public string ColAffinity => Get("AFFINITY", "YAKINLIK", "AFINIDAD", "AFFINITÄT", "AFFINITÉ", "AFINIDADE", "СРОДСТВО", "亲和性", "割り当て", "친화도", "AFFINITÀ");

        public string SelectedProcessHeader => Get("SELECTED PROCESS", "SEÇİLİ SÜREÇ", "PROCESO SELECCIONADO", "AUSGEWÄHLTER PROZESS", "PROCESSUS SÉLECTIONNÉ", "PROCESSO SELECIONADO", "ВЫБРАННЫЙ ПРОЦЕСС", "已选进程", "選択されたプロセス", "선택한 프로세스", "PROCESSO SELEZIONATO");
        public string ProcessPriorityHeader => Get("PROCESS PRIORITY", "SÜREÇ ÖNCELİĞİ", "PRIORIDAD DEL PROCESO", "PROZESSPRIORITÄT", "PRIORITÉ DU PROCESSUS", "PRIORIDADE DO PROCESSO", "ПРИОРИТЕТ ПРОЦЕССА", "进程优先级", "プロセスの優先度", "프로세스 우선순위", "PRIORITÀ PROCESSO");
        public string CpuAffinityHeader => Get("CPU AFFINITY", "İŞLEMCİ YAKINLIĞI", "AFINIDAD DE CPU", "CPU-AFFINITÄT", "AFFINITÉ PROCESSEUR", "AFINIDADE DE CPU", "ПРИВЯЗКА ЦП", "CPU 亲和性", "CPU 割り当て", "CPU 친화도", "AFFINITÀ CPU");

        public string SaveProfile => Get("💾 Save Profile", "💾 Profili Kaydet", "💾 Guardar Perfil", "💾 Profil Speichern", "💾 Enregistrer le profil", "💾 Salvar Perfil", "💾 Сохранить профиль", "💾 保存配置", "💾 プロファイルを保存", "💾 프로필 저장", "💾 Salva Profilo");
        public string RemoveProfile => Get("🗑 Remove Rule", "🗑 Kuralı Kaldır", "🗑 Eliminar Regla", "🗑 Regel Entfernen", "🗑 Supprimer la règle", "🗑 Remover Regra", "🗑 Удалить правило", "🗑 删除规则", "🗑 ルールを削除", "🗑 규칙 제거", "🗑 Rimuovi Regola");

        public string SettingsHeader => Get("SETTINGS", "AYARLAR", "CONFIGURACIÓN", "EINSTELLUNGEN", "PARAMÈTRES", "CONFIGURAÇÕES", "НАСТРОЙКИ", "设置", "設定", "설정", "IMPOSTAZIONI");
        public string SettingsSubheader => Get("Configure system startup, application behavior, language, and automation settings.",
                                                "Sistem başlangıcı, uygulama davranışı, dil ve otomasyon ayarlarını yapılandırın.",
                                                "Configure el inicio del sistema, el comportamiento de la aplicación, el idioma y la automatización.",
                                                "Konfigurieren Sie Systemstart, Anwendungsverhalten, Sprache und Automatisierung.",
                                                "Configurez le démarrage du système, le comportement, la langue et l'automatisation.",
                                                "Configure a inicialização do sistema, comportamento, idioma e automação.",
                                                "Настройка автозапуска, поведения приложения, языка и автоматизации.",
                                                "配置系统自启、应用行为、语言和自动化设置。",
                                                "システム起動、動作、言語、自動化の設定。",
                                                "시스템 시작, 응용 프로그램 동작, 언어 및 자동화 설정.",
                                                "Configura avvio del sistema, comportamento, lingua e automazione.");

        public string GroupStartup => Get("STARTUP & WINDOW BEHAVIOR", "BAŞLANGIÇ VE PENCERE BEVRANIŞI", "INICIO Y COMPORTAMIENTO", "START UND FENSTERVERHALTEN", "DÉMARRAGE ET FENÊTRE", "INICIALIZAÇÃO E JANELA", "АВТОЗАПУСК И ОКНО", "启动与窗口行为", "起動とウィンドウの動作", "시작 및 창 동작", "AVVIO E COMPORTAMENTO");
        public string StartWithWindows => Get("Start at Windows startup", "Windows başlangıcında çalıştır", "Iniciar con Windows", "Mit Windows starten", "Lancer au démarrage de Windows", "Iniciar com o Windows", "Запускать при старте Windows", "随 Windows 启动", "Windows 起動時に実行", "Windows 시작 시 실행", "Avvia con Windows");
        public string StartWithWindowsSub => Get("Automatically launch CoreAffix when you log into Windows.",
                                                   "Windows'a giriş yaptığınızda CoreAffix'i otomatik olarak başlatın.",
                                                   "Iniciar CoreAffix automáticamente al iniciar sesión en Windows.",
                                                   "CoreAffix beim Anmelden bei Windows automatisch starten.",
                                                   "Lancer automatiquement CoreAffix lors de la connexion à Windows.",
                                                   "Iniciar o CoreAffix automaticamente ao fazer login no Windows.",
                                                   "Автоматический запуск CoreAffix при входе в Windows.",
                                                   "登录 Windows 时自动启动 CoreAffix。",
                                                   "Windows にログインしたときに CoreAffix を自動起動します。",
                                                   "Windows에 로그인할 때 CoreAffix를 자동으로 실행합니다.",
                                                   "Avvia automaticamente CoreAffix all'accesso a Windows.");

        public string MinimizeOnClose => Get("Minimize on close", "Kapatıldığında tepsiye küçült", "Minimizar al cerrar", "Beim Schließen minimieren", "Minimiser à la fermeture", "Minimizar ao fechar", "Сворачивать при закрытии", "关闭时最小化", " closed時に最小化", "닫을 때 meo minimization", "Riduci a icona alla chiusura");
        public string MinimizeOnCloseSub => Get("Keep background engine running silently when window is closed.",
                                                 "Pencere kapatıldığında arka plan motorunu sessizce çalışır durumda tutun.",
                                                 "Mantener el motor en segundo plano ejecutándose al cerrar la ventana.",
                                                 "Hintergrundengine beim Schließen des Fensters stumm ausführen.",
                                                 "Garder le moteur d'arrière-plan en cours d'exécution lors de la fermeture.",
                                                 "Manter o motor em segundo plano em execução ao fechar.",
                                                 "Оставлять фоновый движок активным при закрытии окна.",
                                                 "关闭窗口时保持后台引擎静默运行。",
                                                 "ウィンドウを閉じてもバックグラウンドエンジンを実行し続けます。",
                                                 "창을 닫을 때 백그라운드 엔진을 계속 실행합니다.",
                                                 "Mantieni il motore in background attivo alla chiusura.");

        public string GroupAutomation => Get("PROCESS AUTOMATION & REFRESH", "SÜREÇ OTOMASYONU VE YENİLEME", "AUTOMATIZACIÓN DE PROCESOS", "PROZESSAUTOMATISIERUNG", "AUTOMATISATION ET RAFRAÎCHISSEMENT", "AUTOMAÇÃO DE PROCESSOS", "АВТОМАТИЗАЦИЯ И ОБНОВЛЕНИЕ", "进程自动化与刷新", "プロセス自動化と更新", "프로세스 Otomasyonu ve Yenileme", "AUTOMAZIONE PROCESSI E AGGIORNAMENTO");
        public string AutoApplyInstantly => Get("Auto-apply changes instantly", "Değişiklikleri anında uygula", "Aplicar cambios al instante", "Änderungen sofort anwenden", "Appliquer instantanément", "Aplicar alterações instantaneamente", "Применять изменения мгновенно", "即时应用更改", "変更を即座に適用", "変更 사항 즉시 적용", "Applica modifiche all'istante");
        public string AutoSaveProfile => Get("Auto-save to process profile", "Profile otomatik kaydet", "Guardar en perfil automáticamente", "Automatisch im Profil speichern", "Enregistrer auto dans le profil", "Salvar automaticamente no perfil", "Автосохранение в профиль", "自动保存到进程配置", "プロファイルに自動保存", "프로필에自動 저장", "Salva automaticamente nel profilo");

        public string AppLanguageLabel => Get("Application Language", "Uygulama Dili", "Idioma de la aplicación", "Anwendungssprache", "Langue de l'application", "Idioma do aplicativo", "Язык приложения", "应用程序语言", "アプリケーションの言語", "응용 프로그램 언어", "Lingua dell'applicazione");

        private string Get(string en, string tr, string es, string de, string fr, string pt, string ru, string zh, string ja, string ko, string it)
        {
            return CurrentLanguage switch
            {
                "tr" => tr,
                "es" => es,
                "de" => de,
                "fr" => fr,
                "pt" => pt,
                "ru" => ru,
                "zh" => zh,
                "ja" => ja,
                "ko" => ko,
                "it" => it,
                _ => en
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
