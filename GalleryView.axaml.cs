using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Birko.Xaml.Avalonia.Controls;
using Birko.Xaml.Avalonia.Theming;
using Birko.Xaml.Core.Charts;
using Birko.Xaml.Core.Commands;
using Birko.Xaml.Core.Data;
using Birko.Xaml.Core.Forms;
using Birko.Xaml.Core.Kanban;
using Birko.Xaml.Core.Mvvm;
using Birko.Xaml.Core.Navigation;
using Birko.Xaml.Core.Ribbon;
using Birko.Xaml.Core.Theming;
using Birko.Xaml.Shell.Views;

namespace Birko.Xaml.Gallery;

public sealed class DemoContact
{
    public string? FullName { get; set; } = "Ada Lovelace";
    public string? Email { get; set; } = "ada@example.com";
    public string? Password { get; set; } = "hunter2";
    public bool Subscribed { get; set; } = true;
    public string? Plan { get; set; } = "Pro";
    public double Age { get; set; } = 36;
    public DateTime? BirthDate { get; set; } = new DateTime(1990, 5, 20);
    public TimeSpan? PreferredTime { get; set; } = new TimeSpan(9, 0, 0);
    public DateTime? Appointment { get; set; }
    public Birko.Xaml.Core.Forms.DateRange? Vacation { get; set; }
    public System.Collections.Generic.List<string> Interests { get; set; } = new() { "Music" };
    public System.Collections.Generic.List<string>? Keywords { get; set; } = new() { "birko", "xaml" };
    public string? Resume { get; set; }

    public override string ToString() => FullName ?? "(unnamed)";
}

// In-memory data source for the mobile-shell surfaces (the port a real app adapts its store to).
file sealed class GalleryContacts : ICrudDataSource<DemoContact>
{
    private readonly List<DemoContact> _items = new()
    {
        new() { FullName = "Ada Lovelace" }, new() { FullName = "Grace Hopper" }, new() { FullName = "Linus Torvalds" },
    };
    public Task<IReadOnlyList<DemoContact>> GetAllAsync(CancellationToken ct = default) => Task.FromResult<IReadOnlyList<DemoContact>>(_items);
    public Task<DemoContact?> GetAsync(Guid id, CancellationToken ct = default) => Task.FromResult<DemoContact?>(_items.FirstOrDefault());
    public Task<Guid> SaveAsync(DemoContact item, CancellationToken ct = default) { if (!_items.Contains(item)) _items.Add(item); return Task.FromResult(Guid.NewGuid()); }
    public Task DeleteAsync(DemoContact item, CancellationToken ct = default) { _items.Remove(item); return Task.CompletedTask; }
    public DemoContact NewInstance() => new() { FullName = "" };
}

public partial class GalleryView : UserControl
{
    private readonly IThemeManager _themes = new AvaloniaThemeManager();

    public GalleryView()
    {
        AvaloniaXamlLoader.Load(this);
        PopulateForms();
        PopulateTags();
        PopulateRating();
        PopulateTemplatedCombo();
        PopulateToast();
        PopulateViewers();
        PopulateComposites();
        PopulateChrome();
        PopulateOverlays();
        PopulateMobileShell();
        SetupAppRibbon();
        AnimateLevelMeters();
    }

    // ── Framework TASK-1169: a ComboBox whose items are drawn by an item template, closed and open alike. ──
    private void PopulateTemplatedCombo()
    {
        var combo = this.FindControl<ComboBox>("TemplatedCombo")!;
        combo.ItemsSource = new[]
        {
            new SwatchChoice("Ocean", Brushes.SteelBlue),
            new SwatchChoice("Forest", Brushes.SeaGreen),
            new SwatchChoice("Sunset", Brushes.Coral),
        };
        combo.SelectedIndex = 0;
    }

    // ── The level meter demo (TASK-672): three meters moving like audio, each peak held a moment, then falling. ──
    private void AnimateLevelMeters()
    {
        var meters = new[] { "LevelLive1", "LevelLive2", "LevelLive3" }.Select(n => this.FindControl<BLevelMeter>(n)).OfType<BLevelMeter>().ToArray();
        var random = new System.Random(7);
        var held = new int[meters.Length];
        var timer = new global::Avalonia.Threading.DispatcherTimer { Interval = System.TimeSpan.FromMilliseconds(60) };
        timer.Tick += (_, _) =>
        {
            for (int i = 0; i < meters.Length; i++)
            {
                var m = meters[i];
                m.Level = System.Math.Clamp(m.Level + (random.NextDouble() - 0.48) * 0.18, 0.05, 1);
                if (m.Level >= m.PeakLevel) { m.PeakLevel = m.Level; held[i] = 15; }
                else if (--held[i] <= 0) m.PeakLevel = System.Math.Max(m.Level, m.PeakLevel - 0.02);
            }
        };
        AttachedToVisualTree += (_, _) => timer.Start();
        DetachedFromVisualTree += (_, _) => timer.Stop();
    }

    // ── The header ribbon (TASK-783) ──
    // Gallery picks a section, Appearance the theme, Help the About and the links — the Birko.Web.Playground's layout,
    // so the two galleries read alike. Sections are the StackPanels under #Sections, each Tag'd with its id.

    private static readonly (string Id, string Label, string Icon, string About)[] SectionList =
    {
        ("controls", "Controls", "⌨", "Buttons, inputs, choices, progress, menus, breadcrumbs and sliders."),
        ("forms", "Forms & data", "▤", "A schema-driven form, a tag input, a data grid and a tree."),
        ("viewers", "Viewers", "🔍", "Object and XML trees, the JSON / XML diff and a Markdown editor."),
        ("composites", "Composites", "▦", "Expanders, a kanban board and charts."),
        ("chrome", "Chrome", "▭", "The ribbon on its own, with its looks to try."),
        ("overlays", "Overlays", "❐", "Modal, form modal, drawer and the Ctrl+K command palette."),
        ("mobile", "Mobile shell", "📱", "The phone shell: top bar and bottom navigation."),
    };

    private static readonly (string Id, string Label, string Url, string Icon, string About)[] HelpLinks =
    {
        ("source", "Source", "https://github.com/Birko-Framework/Birko.Framework/tree/main/Birko.Xaml.Avalonia", "⌥",
            "Birko.Xaml.Core, .Avalonia and .Shell on GitHub."),
        ("guide", "Guide", "https://github.com/Birko-Framework/Birko.Framework/wiki/Desktop-XAML", "📖",
            "How to use Birko.Xaml in an app, on the framework wiki."),
        ("web", "Web gallery", "https://birko-framework.github.io/Birko.Web.Playground/", "🌐",
            "The same design system on the web: Birko.Web's live component gallery."),
        ("downloads", "Downloads", "https://github.com/Birko-Framework/Birko.Xaml.Gallery/releases/latest", "⤓",
            "This gallery for Windows, macOS and Linux, built on every change."),
    };

    private void SetupAppRibbon()
    {
        var ribbon = this.FindControl<Ribbon>("AppRibbon")!;
        ribbon.Tabs = new[]
        {
            new RibbonTab { Id = "gallery", Label = "Gallery", Groups = new[]
            {
                new RibbonGroup { Label = "Section", Icon = "▦", Items = SectionList.Select((s, i) => new RibbonItem
                {
                    Id = $"sec:{s.Id}", Label = s.Label, Icon = s.Icon, Description = s.About,
                    ToggleGroup = "section", Pressed = i == 0, Run = () => ShowSection(s.Id),
                }).ToArray() },
            }},
            new RibbonTab { Id = "appearance", Label = "Appearance", Groups = new[]
            {
                new RibbonGroup { Label = "Theme", Icon = "🎨", Items = _themes.Available.Select(th => new RibbonItem
                {
                    Id = $"theme:{th.Id}", Label = th.Label, Icon = th.Icon ?? (th.IsDark ? "☾" : "☀"),
                    Description = th.IsDark ? "A dark theme, generated from tokens.json." : "A light theme, generated from tokens.json.",
                    ToggleGroup = "theme", Pressed = th.Id == _themes.Current.Id, Run = () => _themes.SetTheme(th.Id),
                }).ToArray() },
            }},
            new RibbonTab { Id = "help", Label = "Help", Groups = new[]
            {
                new RibbonGroup { Label = "Start", Icon = "ℹ", Items = new[]
                {
                    new RibbonItem { Id = "about", Label = "About", Icon = "ℹ", Description = "What this gallery is and how to read it.",
                        Run = () => this.FindControl<Modal>("AboutModal")!.IsOpen = true },
                } },
                new RibbonGroup { Label = "Links", Icon = "🔗", Items = HelpLinks.Select(l => new RibbonItem
                {
                    Id = l.Id, Label = l.Label, Icon = l.Icon, Description = l.About, Run = () => OpenUrl(l.Url),
                }).ToArray() },
            }},
        };
        // A theme picked elsewhere (the command palette's "Toggle theme") still moves the pressed button.
        _themes.ThemeChanged += th => ribbon.SetPressed($"theme:{th.Id}", true, "appearance");
    }

    /// <summary>Shows one section; also used by <c>--screenshots</c> to render each in turn.</summary>
    public void ShowSection(string id)
    {
        foreach (var child in this.FindControl<Panel>("Sections")!.Children)
            child.IsVisible = Equals(child.Tag, id);
        this.FindControl<ScrollViewer>("Body")!.Offset = default;
        this.FindControl<Ribbon>("AppRibbon")!.SetPressed($"sec:{id}", true, "gallery");
    }

    public static IEnumerable<string> SectionIds => SectionList.Select(s => s.Id);

    public IThemeManager Themes => _themes;

    private void OpenUrl(string url)
    {
        if (TopLevel.GetTopLevel(this) is { } top) _ = top.Launcher.LaunchUriAsync(new Uri(url));
    }

    private void OnCloseAbout(object? sender, RoutedEventArgs e) =>
        this.FindControl<Modal>("AboutModal")!.IsOpen = false;

    // ── Ctrl+K opens the palette ──
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key == Key.K && e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            this.FindControl<CommandPalette>("DemoPalette")!.IsOpen = true;
            e.Handled = true;
        }
    }

    private void PopulateForms()
    {
        var form = this.FindControl<Form>("DemoForm")!;
        form.Fields = new[]
        {
            new FormField { Name = nameof(DemoContact.FullName), Label = "Full name", Required = true, Hint = "As it appears on your ID" },
            new FormField { Name = nameof(DemoContact.Email), Label = "Email", Type = FieldType.Email, Placeholder = "you@example.com" },
            new FormField { Name = nameof(DemoContact.Password), Label = "Password", Type = FieldType.Password, Placeholder = "••••••••" },
            new FormField { Name = nameof(DemoContact.Subscribed), Label = "Subscribed", Type = FieldType.Switch },
            new FormField { Name = nameof(DemoContact.Plan), Label = "Plan", Type = FieldType.Radio,
                Options = new object[] { "Free", "Pro", "Enterprise" } },
            new FormField { Name = nameof(DemoContact.Age), Label = "Age", Type = FieldType.Number, Min = 0, Max = 120, Hint = "0–120" },
            new FormField { Name = nameof(DemoContact.BirthDate), Label = "Birth date", Type = FieldType.Date },
            new FormField { Name = nameof(DemoContact.PreferredTime), Label = "Preferred time", Type = FieldType.Time },
            new FormField { Name = nameof(DemoContact.Appointment), Label = "Appointment", Type = FieldType.DateTime },
            new FormField { Name = nameof(DemoContact.Vacation), Label = "Vacation", Type = FieldType.DateRange },
            new FormField { Name = nameof(DemoContact.Interests), Label = "Interests", Type = FieldType.MultiSelect,
                Options = new object[] { "Music", "Sports", "Travel", "Tech" } },
            new FormField { Name = nameof(DemoContact.Keywords), Label = "Keywords", Type = FieldType.Tags },
            new FormField { Name = nameof(DemoContact.Resume), Label = "Résumé", Type = FieldType.File },
        };
        form.Model = new DemoContact();

        // Clickable crumbs (BreadcrumbItem with Run/Href) — the last is the current location.
        var crumbStatus = this.FindControl<TextBlock>("DemoCrumbStatus")!;
        var crumb = this.FindControl<Breadcrumb>("DemoCrumb")!;
        crumb.ItemsSource = new[]
        {
            new BreadcrumbItem { Label = "Home", Href = "#/", Run = () => crumbStatus.Text = "Navigated: Home" },
            new BreadcrumbItem { Label = "Contacts", Href = "#/contacts", Run = () => crumbStatus.Text = "Navigated: Contacts" },
            new BreadcrumbItem { Label = "Ada Lovelace" }, // current — static
        };
        crumb.ItemInvoked += (_, item) => crumbStatus.Text = $"Navigated: {item.Label} ({item.Href})";

        this.FindControl<DataGrid>("DemoGrid")!.ItemsSource = new[]
        {
            new DemoContact { FullName = "Ada Lovelace", Email = "ada@example.com", Plan = "Pro" },
            new DemoContact { FullName = "Grace Hopper", Email = "grace@example.com", Plan = "Enterprise" },
            new DemoContact { FullName = "Linus Torvalds", Email = "linus@example.com", Plan = "Free" },
        };
    }

    private void PopulateViewers()
    {
        this.FindControl<ObjectTree>("DemoJson")!.Json =
            "{\"user\":{\"name\":\"Ada Lovelace\",\"age\":36,\"active\":true},"
            + "\"roles\":[\"admin\",\"editor\"],\"lastLogin\":null}";

        this.FindControl<XmlViewer>("DemoXml")!.Xml =
            "<order id=\"1024\" status=\"open\"><customer>Ada Lovelace</customer>"
            + "<lines><line sku=\"A-1\" qty=\"2\" /><line sku=\"B-9\" qty=\"1\" /></lines></order>";

        PopulateDiff();

        this.FindControl<MarkdownEditor>("DemoMarkdown")!.Markdown =
            "# Notes\n\nBirko.Xaml **Tier-2** composites.\n\n- viewers\n- kanban\n- chart\n\n"
            + "Run with `dotnet run`.";
    }

    // FEATURE-020 / TASK-772: the JSON / XML diff viewer. The two boxes are the sides; editing either compares again,
    // so a broken body shows its parse error. Options mirror the web demo: Url ignored, Items paired by Id.
    private const string DiffJsonA =
        "{\n  \"Name\": \"x\",\n  \"Url\": \"https://www.finstat.sk/1\",\n  \"Same\": { \"k\": 1 },\n"
        + "  \"Items\": [{ \"Id\": 1, \"v\": 1 }, { \"Id\": 2, \"v\": 2 }],\n  \"gone\": true\n}";
    private const string DiffJsonB =
        "{\n  \"Name\": \"y\",\n  \"Url\": \"https://test.finstat.sk/1\",\n  \"Same\": { \"k\": 1 },\n"
        + "  \"Items\": [{ \"Id\": 2, \"v\": 2 }, { \"Id\": 1, \"v\": 5 }],\n  \"extra\": 1\n}";
    private const string DiffXmlA =
        "<EliteCZResult xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"><Ico>00177041</Ico><UnReliability xsi:nil=\"true\"/>"
        + "<Contacts><Contact><Contact>326817192</Contact><Type>Phone</Type></Contact></Contacts>"
        + "<OtherCzNaces><CzNace><Code>29</Code><Text>Výroba</Text></CzNace><CzNace><Code>30</Code><Text>Jiné</Text></CzNace></OtherCzNaces>"
        + "<Offices><Count>3</Count></Offices></EliteCZResult>";
    private const string DiffXmlB =
        "<EliteCZResult xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"><Ico>00177041</Ico><UnReliability xsi:nil=\"true\"/>"
        + "<Contacts><Contact><Contact>326817192</Contact><Type>Phone</Type></Contact></Contacts>"
        + "<OtherCzNaces><CzNace><Code>29</Code><Text>Výroba</Text></CzNace></OtherCzNaces>"
        + "<Offices><Count>4</Count></Offices><New>1</New></EliteCZResult>";

    // FEATURE-020 / TASK-774: TagInput as the FinStat tester uses it, a list of IČOs; the last event is shown below it.
    private void PopulateTags()
    {
        var tags = this.FindControl<TagInput>("DemoTags")!;
        var log = this.FindControl<TextBlock>("DemoTagsLog")!;
        tags.Separators = ",; \n\t";
        tags.TagAdded += (_, e) => log.Text = $"added {e.Tag} — {e.Tags.Count} tag(s)";
        tags.TagRemoved += (_, e) => log.Text = $"removed {e.Tag} — {e.Tags.Count} tag(s)";
        tags.TagRejected += (_, e) => log.Text = $"refused {e.Tag}: {(e.Reason == TagRejectReason.Duplicate ? "duplicate" : "max count")}";
    }

    // TASK-1151: the rating reports each user pick; a programmatic set reports nothing.
    private void PopulateRating()
    {
        var rating = this.FindControl<BRating>("DemoRating")!;
        var log = this.FindControl<TextBlock>("DemoRatingLog")!;
        rating.ValueChanged += (_, e) => log.Text = $"rated {e.NewValue} of {rating.EffectiveMaximum} (was {e.OldValue})";
        var clearable = this.FindControl<BRating>("ClearableRating")!;
        var clearLog = this.FindControl<TextBlock>("ClearableRatingLog")!;
        clearable.ValueChanged += (_, e) => clearLog.Text = e.NewValue == 0 ? $"cleared (was {e.OldValue}): {clearable.AccessibleName}" : $"rated {e.NewValue} (was {e.OldValue})";
    }

    // TASK-1152: the toast, plain and with an Undo action, through the DialogService an app would use.
    private void PopulateToast()
    {
        var dialogs = new Birko.Xaml.Avalonia.Dialogs.DialogService(() => this.FindControl<Panel>("GalleryRoot"));
        var log = this.FindControl<TextBlock>("ToastLog")!;
        var undone = 0;
        this.FindControl<Button>("ToastPlain")!.Click += (_, _) => dialogs.Notify("Saved", Birko.Xaml.Core.Dialogs.NotifyVariant.Success);
        this.FindControl<Button>("ToastUndo")!.Click += (_, _) => dialogs.Notify("Photo deleted",
            new Birko.Xaml.Core.Dialogs.NotifyAction(() => log.Text = $"Undo ran ({++undone})"));
    }

    private void PopulateDiff()
    {
        var viewer = this.FindControl<JsonDiffViewer>("DemoDiff")!;
        var a = this.FindControl<TextBox>("DiffSideA")!;
        var b = this.FindControl<TextBox>("DiffSideB")!;
        var format = this.FindControl<ComboBox>("DiffFormat")!;
        viewer.Options = new Birko.Xaml.Core.Diff.JsonDiffOptions
        {
            Ignore = ["Url"],
            Arrays = [new Birko.Xaml.Core.Diff.JsonArrayRule("Items") { Key = "Id" }],
        };

        void Load(string sideA, string sideB, int formatIndex)
        {
            format.SelectedIndex = formatIndex;
            a.Text = sideA;
            b.Text = sideB;
        }

        a.TextChanged += (_, _) => viewer.RawA = a.Text;
        b.TextChanged += (_, _) => viewer.RawB = b.Text;
        format.SelectionChanged += (_, _) => viewer.Format = format.SelectedIndex == 1 ? JsonDiffFormat.Xml : JsonDiffFormat.Json;
        this.FindControl<Button>("DiffJsonSample")!.Click += (_, _) => Load(DiffJsonA, DiffJsonB, 0);
        this.FindControl<Button>("DiffXmlSample")!.Click += (_, _) => Load(DiffXmlA, DiffXmlB, 1);
        Load(DiffJsonA, DiffJsonB, 0);
    }

    private void PopulateComposites()
    {
        KanbanColumn Col(string id, string title, params string[] cards)
        {
            var c = new KanbanColumn { Id = id, Title = title };
            foreach (var t in cards) c.Cards.Add(new KanbanCard { Id = t, Title = t });
            return c;
        }
        this.FindControl<Kanban>("DemoKanban")!.Columns = new[]
        {
            Col("todo", "To Do", "Design tokens", "Theme system"),
            Col("doing", "In Progress", "Tier-1 controls"),
            Col("done", "Done", "Gallery", "Core VMs"),
        };

        var chart = this.FindControl<BChart>("DemoChart")!;
        chart.Kind = ChartKind.Line;
        chart.Labels = new[] { "Jan", "Feb", "Mar", "Apr", "May" };
        chart.Series = new[]
        {
            new ChartSeries { Name = "Revenue", Values = new double[] { 12, 18, 15, 24, 30 } },
            new ChartSeries { Name = "Costs", Values = new double[] { 8, 10, 9, 12, 14 } },
        };
    }

    private void PopulateChrome()
    {
        // Every demo command reports itself, so "it ran and the ribbon re-collapsed" is observable. Without
        // this the reviewer could see the reveal close but not whether the command had actually fired.
        RibbonItem I(string label, string icon, string? description = null, string? shortcut = null) => new()
        {
            Id = label, Label = label, Icon = icon, Description = description, Shortcut = shortcut,
            Run = () => this.FindControl<TextBlock>("DemoRibbonLastCommand")!.Text =
                $"{label}  (at {DateTime.Now:HH:mm:ss})",
        };

        static RibbonItem Toggle(RibbonItem i, bool pressed = false, string? set = null) => new()
        {
            Id = i.Id, Label = i.Label, Icon = i.Icon, Description = i.Description, Shortcut = i.Shortcut, Run = i.Run,
            Toggle = set is null, ToggleGroup = set, Pressed = pressed,
        };

        RibbonMenuItem Choice(string label, string? icon = null, string? shortcut = null, bool disabled = false) => new()
        {
            Id = label, Label = label, Icon = icon, Shortcut = shortcut, Disabled = disabled,
            Run = () => this.FindControl<TextBlock>("DemoRibbonLastCommand")!.Text = $"{label}  (at {DateTime.Now:HH:mm:ss})",
        };
        static RibbonItem WithMenu(RibbonItem i, bool split, params RibbonMenuEntry[] menu) => new()
        {
            Id = i.Id, Label = i.Label, Icon = i.Icon, Description = i.Description, Shortcut = i.Shortcut, Run = i.Run, Size = i.Size,
            Menu = menu, Split = split,
        };
        // An item's own size (Birko TASK-120 / 122): an anchor, kept as an offset from its group as the group degrades.
        static RibbonItem Sized(RibbonItem i, RibbonGroupSize size) => new()
        {
            Id = i.Id, Label = i.Label, Icon = i.Icon, Description = i.Description, Shortcut = i.Shortcut, Run = i.Run, Size = size,
        };

        // Deliberately dense — an Office-sized ribbon (8 tabs, and 6 groups on the active tab), so the
        // overflow behaviour is actually observable: everything fits on a maximized window, and
        // narrowing it reveals the tab-strip and groups-row chevrons (STORY-049/TASK-097). With the
        // old 2-tab / 2-group demo nothing ever overflowed, so the fix could not be reviewed by hand.
        // The launcher reports itself on the same line as the commands (TASK-756).
        this.FindControl<Ribbon>("DemoRibbon")!.GroupLauncherInvoked += (_, e) =>
            this.FindControl<TextBlock>("DemoRibbonLastCommand")!.Text = $"{e.GroupId} dialog  (at {DateTime.Now:HH:mm:ss})";
        // The Quick Access Toolbar (TASK-759): right-click a command to add it. The app saves the choice (the
        // ribbon writes no file); this demo keeps it under LocalApplicationData and restores it at start.
        var demoRibbon = this.FindControl<Ribbon>("DemoRibbon")!;
        demoRibbon.PropertyChanged += (_, e) => { if (e.Property == Ribbon.IsPinnedProperty) ShowRibbonPinState(demoRibbon); };
        demoRibbon.SetQuickAccess(new[] { I("Save", "💾", "Save the document.", "Ctrl+S"), I("Undo", "↶", null, "Ctrl+Z"), I("Redo", "↷", null, "Ctrl+Y") });
        demoRibbon.QuickAccessChanged += (_, refs) =>
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(QuickAccessFile)!);
            System.IO.File.WriteAllLines(QuickAccessFile, refs);
            this.FindControl<TextBlock>("DemoRibbonLastCommand")!.Text = $"Toolbar saved: {string.Join(", ", refs)}";
        };
        this.FindControl<Ribbon>("DemoRibbon")!.Tabs = new[]
        {
            new RibbonTab { Id = "home", Label = "Home", Groups = new[]
            {
                // Priorities are set deliberately so the degrade ORDER is visible while resizing: a lower
                // ScalingPriority gives way first, so Export collapses long before Clipboard is touched.
                // Clipboard is also floored at Small, so it never folds into a flyout however narrow the
                // window gets — the hero group stays directly clickable.
                new RibbonGroup { Label = "Clipboard", Icon = "📋", ScalingPriority = 100, MinSize = RibbonGroupSize.Small,
                    // Descriptions and shortcuts feed the rich tooltips (TASK-753), as in the web Playground's demo.
                    Items = new[]
                    {
                        // A split button: Paste pastes, its ▾ opens the menu (TASK-755), as in the web Playground.
                        // Large: Word's big Paste beside the stacked rest (Birko TASK-122), as in the web Playground.
                        WithMenu(Sized(I("Paste", "📋", "Add content from the clipboard.", "Ctrl+V"), RibbonGroupSize.Large), split: true,
                            Choice("Paste as text", "📝", "Ctrl+Shift+V"), Choice("Paste as picture", "🖼"),
                            RibbonMenuEntry.Separator, Choice("Paste special…", null, "Ctrl+Alt+V")),
                        I("Cut", "✂", "Remove the selection and put it on the clipboard.", "Ctrl+X"),
                        I("Copy", "🗐", "Put a copy of the selection on the clipboard.", "Ctrl+C"),
                        I("Format Painter", "🖌", "Copy the formatting of the selection to another place.", "Ctrl+Shift+C"),
                    } },
                new RibbonGroup { Label = "Records", Icon = "🗃", ScalingPriority = 80,
                    Items = new[] { I("New", "➕"), I("Delete", "🗑"), I("Duplicate", "⧉") } },
                new RibbonGroup { Label = "Font", Icon = "𝖠", ScalingPriority = 60, Launcher = true, // the corner arrow (TASK-756)
                    // Bold and Italic are toggles, Columns / Rows a one-of set (TASK-754), as in the web Playground.
                    Items = new[]
                    {
                        // Inputs (TASK-762), as in the web Playground: both dropdowns take a value not in their list.
                        new RibbonItem { Id = "font-name", Label = "Font", Description = "Pick or type a font.", Field = new RibbonField
                        {
                            Type = RibbonFieldType.Select, FreeText = true, Value = "Calibri", Width = 10,
                            Options = new[] { "Calibri", "Arial", "Cambria", "Consolas", "Segoe UI" }.Select(f => new RibbonFieldOption { Value = f, Label = f }).ToList(),
                        } },
                        new RibbonItem { Id = "font-size", Label = "Size", Description = "Pick or type a size.", Field = new RibbonField
                        {
                            Type = RibbonFieldType.Select, FreeText = true, Value = "11", Width = 3,
                            Options = new[] { "8", "9", "10", "11", "12", "14", "16", "20", "24" }.Select(v => new RibbonFieldOption { Value = v, Label = v }).ToList(),
                        } },
                        Toggle(I("Bold", "𝐁", "Make the selected text bold.", "Ctrl+B"), pressed: true),
                        Toggle(I("Italic", "𝑰")),
                        I("Colour", "🎨"),
                    } },
                // A gallery (TASK-761), as in the web Playground: framed by default, the look picked under the ribbon.
                new RibbonGroup { Label = "Styles", Icon = "🅰", ScalingPriority = 50,
                    Items = new[]
                    {
                        new RibbonItem { Id = "styles", Label = "Styles", Gallery = new RibbonGallery
                        {
                            Selected = "normal",
                            Items = new[] { ("normal", "Normal", "Aa"), ("h1", "Heading 1", "H1"), ("h2", "Heading 2", "H2"), ("title", "Title", "T"),
                                ("subtitle", "Subtitle", "St"), ("quote", "Quote", "❝"), ("code", "Code", "{}"), ("emphasis", "Emphasis", "𝑒") }
                                .Select(s => new RibbonGalleryItem { Id = s.Item1, Label = s.Item2, Preview = s.Item3 }).ToList(),
                        } },
                    } },
                new RibbonGroup { Label = "Layout", Icon = "▥", ScalingPriority = 40,
                    Items = new[]
                    {
                        Toggle(I("Columns", "▥"), pressed: true, set: "orient"), Toggle(I("Rows", "▤"), set: "orient"),
                        new RibbonItem { Id = "height", Label = "Height", Description = "Row height; ↑ ↓ step it.", Field = new RibbonField
                        {
                            Type = RibbonFieldType.Number, Value = "12", Min = 4, Max = 40, Step = 2, Width = 4,
                        } },
                    } },
                new RibbonGroup { Label = "Review", Icon = "💬", ScalingPriority = 20,
                    Items = new[] { I("Comment", "💬"), I("Track", "✓") } },
                new RibbonGroup { Label = "Export", Icon = "📤", ScalingPriority = 0,
                    Items = new[]
                    {
                        I("PDF", "📄"),
                        WithMenu(I("CSV", "📊"), split: false,
                            Choice("Comma separated"), Choice("Semicolon separated"), Choice("UTF-8 with BOM", disabled: true)),
                        I("Print", "🖨"),
                    } },
            }},
            new RibbonTab { Id = "insert", Label = "Insert", Groups = new[]
            {
                new RibbonGroup { Label = "Media", Items = new[] { I("Image", "\U0001F5BC"), I("Table", "▦") } },
            }},
            new RibbonTab { Id = "design", Label = "Design", Groups = new[]
            {
                new RibbonGroup { Label = "Themes", Items = new[] { I("Palette", "\U0001F3A8"), I("Fonts", "\U0001D5A0") } },
            }},
            new RibbonTab { Id = "data", Label = "Data", Groups = new[]
            {
                new RibbonGroup { Label = "Query", Items = new[] { I("Filter", "\U0001F50D"), I("Sort", "↕") } },
            }},
            new RibbonTab { Id = "view", Label = "View", Groups = new[]
            {
                new RibbonGroup { Label = "Zoom", Items = new[] { I("Zoom In", "\U0001F50D"), I("Reset", "↺") } },
            }},
            new RibbonTab { Id = "automate", Label = "Automate", Groups = new[]
            {
                new RibbonGroup { Label = "Macros", Items = new[] { I("Record", "⏺"), I("Run", "▶") } },
            }},
            new RibbonTab { Id = "developer", Label = "Developer", Groups = new[]
            {
                new RibbonGroup { Label = "Tools", Items = new[] { I("Console", "\U0001F5A5"), I("Inspect", "\U0001F50E") } },
            }},
            new RibbonTab { Id = "help", Label = "Help", Groups = new[]
            {
                new RibbonGroup { Label = "Support", Items = new[] { I("Docs", "\U0001F4D8"), I("Contact", "✉") } },
            }},
            // Contextual tabs (TASK-760): shown while "a table is selected", as in the web Playground.
            new RibbonTab { Id = "table-design", Label = "Table Design", ContextualSet = "table", Groups = new[]
            {
                new RibbonGroup { Label = "Table Styles", Items = new[] { I("Banded Rows", "▤"), I("Header Row", "▔") } },
            }},
            new RibbonTab { Id = "table-layout", Label = "Layout", ContextualSet = "table", Groups = new[]
            {
                new RibbonGroup { Label = "Rows & Columns", Items = new[] { I("Insert Above", "⤒"), I("Insert Below", "⤓"), I("Delete Row", "🗑") } },
            }},
        };
        demoRibbon.FieldChanged += (_, e) =>
            this.FindControl<TextBlock>("DemoRibbonLastCommand")!.Text = $"{e.ItemId} = {e.Value}  (at {DateTime.Now:HH:mm:ss})";
        demoRibbon.GalleryItemPicked += (_, e) =>
            this.FindControl<TextBlock>("DemoRibbonLastCommand")!.Text = $"{e.ParentId}: {e.ItemId}  (at {DateTime.Now:HH:mm:ss})";
        demoRibbon.SetContextualSets(new[] { new RibbonContextualSet { Id = "table", Label = "Table Tools", Color = RibbonContextualColor.Success } });
        if (System.IO.File.Exists(QuickAccessFile)) demoRibbon.SetQuickAccessRefs(System.IO.File.ReadAllLines(QuickAccessFile));
    }

    private static readonly string QuickAccessFile = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Birko.Xaml.Gallery", "quick-access.txt");

    // TASK-760 — selecting a table shows its contextual set and opens it; deselecting hides it and goes back.
    private void OnRibbonTableSelected(object? sender, RoutedEventArgs e)
    {
        var ribbon = this.FindControl<Ribbon>("DemoRibbon")!;
        if (this.FindControl<CheckBox>("DemoRibbonTableSelected")!.IsChecked == true) ribbon.ShowContextual("table", select: true);
        else ribbon.HideContextual("table");
    }

    private void OnRibbonContextualStyle(object? sender, SelectionChangedEventArgs e)
    {
        // Raised while the XAML is still loading (its first pick), before the names resolve; that pick is the default.
        if (!IsInitialized) return;
        if (this.FindControl<Ribbon>("DemoRibbon") is not { } ribbon || sender is not ComboBox box) return;
        ribbon.ContextualStyle = (RibbonContextualStyle)System.Math.Max(0, box.SelectedIndex);
    }

    private void OnRibbonFieldCaption(object? sender, SelectionChangedEventArgs e)
    {
        // Raised while the XAML is still loading (its first pick), before the names resolve; that pick is the default.
        if (!IsInitialized) return;
        if (this.FindControl<Ribbon>("DemoRibbon") is not { } ribbon || sender is not ComboBox box) return;
        ribbon.FieldCaption = (RibbonFieldCaption)System.Math.Max(0, box.SelectedIndex);
    }

    private void OnRibbonGalleryStyle(object? sender, SelectionChangedEventArgs e)
    {
        // Raised while the XAML is still loading (its first pick), before the names resolve; that pick is the default.
        if (!IsInitialized) return;
        if (this.FindControl<Ribbon>("DemoRibbon") is not { } ribbon || sender is not ComboBox box) return;
        ribbon.GalleryStyle = (RibbonGalleryStyle)System.Math.Max(0, box.SelectedIndex);
    }

    // TASK-101 — the pin toggle, so the two collapse modes are comparable by hand: pinned keeps the body
    // in the layout, unpinned reveals it temporarily as an overlay and re-collapses after a command.
    private void OnToggleRibbonPin(object? sender, RoutedEventArgs e)
    {
        var ribbon = this.FindControl<Ribbon>("DemoRibbon")!;
        ribbon.IsPinned = !ribbon.IsPinned; // unpinned is collapsed, pinned is open: the ribbon keeps them one state
    }

    // The label follows the ribbon, which the chevron, a double-click and Ctrl+F1 also pin and unpin.
    private void ShowRibbonPinState(Ribbon ribbon)
    {
        this.FindControl<Button>("DemoRibbonPinToggle")!.Content =
            ribbon.IsPinned ? "Unpin the ribbon" : "Pin the ribbon";
        this.FindControl<TextBlock>("DemoRibbonPinState")!.Text = ribbon.IsPinned
            ? "pinned — the body sits in the layout"
            : "unpinned — click a tab to reveal it temporarily over the page";
    }

    private void PopulateOverlays()
    {
        this.FindControl<FormModal>("DemoFormModal")!.Fields = new[]
        {
            new FormField { Name = nameof(DemoContact.FullName), Label = "Name", Required = true },
            new FormField { Name = nameof(DemoContact.Email), Label = "Email" },
        };

        this.FindControl<CommandPalette>("DemoPalette")!.Commands = new[]
        {
            new CommandItem { Id = "n", Label = "New contact", Group = "Contacts" },
            new CommandItem { Id = "i", Label = "Import CSV", Group = "Data" },
            new CommandItem { Id = "t", Label = "Toggle theme", Group = "App", Run = () => _themes.SetTheme("dark") },
        };
    }

    private void PopulateMobileShell()
    {
        var data = new GalleryContacts();
        var nav = new NavigationService().Register(
            new ModuleDefinition { Id = "home", Label = "Home", Icon = "🏠", CreateViewModel = () => { var vm = new ListPageViewModel<DemoContact>(data); vm.LoadAsync(); return vm; } },
            new ModuleDefinition { Id = "log", Label = "Log", Icon = "➕", CreateViewModel = () => { var vm = new ListPageViewModel<DemoContact>(data); vm.LoadAsync(); return vm; } },
            new ModuleDefinition { Id = "stats", Label = "Stats", Icon = "📊", CreateViewModel = () => { var vm = new ListPageViewModel<DemoContact>(data); vm.LoadAsync(); return vm; } });
        var shell = new ShellViewModel(nav, _themes) { Title = "Reps" };
        nav.Navigate("home");
        this.FindControl<MobileShellView>("DemoMobileShell")!.DataContext = shell;
    }

    private void OnOpenModal(object? sender, RoutedEventArgs e) =>
        this.FindControl<Modal>("DemoModal")!.IsOpen = true;

    private void OnOpenFormModal(object? sender, RoutedEventArgs e)
    {
        var fm = this.FindControl<FormModal>("DemoFormModal")!;
        fm.Model = new DemoContact { FullName = "", Email = "" };
        fm.IsOpen = true;
    }

    private void OnOpenDrawer(object? sender, RoutedEventArgs e) =>
        this.FindControl<Drawer>("DemoDrawer")!.IsOpen = true;

    private void OnOpenPalette(object? sender, RoutedEventArgs e) =>
        this.FindControl<CommandPalette>("DemoPalette")!.IsOpen = true;
}

/// <summary>An item of the templated ComboBox demo (framework TASK-1169); its ToString is the record text the fix hides.</summary>
public sealed record SwatchChoice(string Name, IBrush Brush);
