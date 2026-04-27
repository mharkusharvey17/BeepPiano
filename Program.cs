using System;
<<<<<<< HEAD
using System.Diagnostics;
using System.Collections.Generic;
using Gtk;

Application.Init();

// --- 1. STATE MANAGEMENT ---
int currentOctave = 4;
string currentMajor = "None"; 

Dictionary<string, double> baseFreqs = new() {
    { "C", 261.63 }, { "C#", 277.18 }, { "Db", 277.18 },
    { "D", 293.66 }, { "D#", 311.13 }, { "Eb", 311.13 },
    { "E", 329.63 }, { "F", 349.23 }, { "F#", 369.99 },
    { "G", 392.00 }, { "G#", 415.30 }, { "Ab", 415.30 },
    { "A", 440.00 }, { "A#", 466.16 }, { "Bb", 466.16 },
    { "B", 493.88 }
};

// --- 2. MAIN WINDOW SETUP ---
Window win = new("Ubuntu Pro Piano - Digital Edition");
win.SetDefaultSize(600, 450);
win.DeleteEvent += (o, e) => Application.Quit();

// CSS for a clean look
var cssProvider = new CssProvider();
cssProvider.LoadFromData(@"
    button { border-radius: 4px; font-weight: bold; }
    .white-key { background-color: #ffffff; color: #2e3440; border: 1px solid #d8dee9; }
    .black-key { background-color: #2e3440; color: #eceff4; border: 1px solid #4c566a; }
    .white-key:hover { background-color: #e5e9f0; }
    .black-key:hover { background-color: #434c5e; }
");
StyleContext.AddProviderForScreen(Gdk.Screen.Default, cssProvider, 800);

VBox root = new(false, 0) { BorderWidth = 15 };
Grid pianoGrid = new() { ColumnHomogeneous = true, RowSpacing = 5, ColumnSpacing = 2 };

Button settingsBtn = new("⚙ Settings");
settingsBtn.Clicked += (s, e) => OpenSettings();

root.PackStart(settingsBtn, false, false, 10);
root.PackStart(pianoGrid, true, true, 0);

BuildPiano(); // Initial draw

win.Add(root);
win.ShowAll();

// --- 3. START APP ---
Application.Run();

// --- 4. FUNCTIONS ---

void BuildPiano() {
    foreach (var child in pianoGrid.Children) pianoGrid.Remove(child);
    double multiplier = Math.Pow(2, currentOctave - 4);

    // White Keys
    string[] wNames = { "C", "D", "E", "F", "G", "A", "B" };
    for (int i = 0; i < wNames.Length; i++) {
        double f = baseFreqs[wNames[i]] * multiplier;
        Button btn = new(wNames[i]);
        btn.StyleContext.AddClass("white-key");
        btn.SetSizeRequest(60, 150);
        btn.Clicked += (s, e) => RunDigitalBeep(f, 200);
        pianoGrid.Attach(btn, i * 2, 1, 2, 1);
    }

    // Black Keys Logic
    List<dynamic> activeBlackKeys = new();
    if (currentMajor == "C") {
        activeBlackKeys.Add(new { N = "C#", Col = 1 });
        activeBlackKeys.Add(new { N = "F#", Col = 7 });
        activeBlackKeys.Add(new { N = "G#", Col = 9 });
        activeBlackKeys.Add(new { N = "A#", Col = 11 });
    } 
    else if (currentMajor == "B") {
        activeBlackKeys.Add(new { N = "Db", Col = 1 });
        activeBlackKeys.Add(new { N = "Eb", Col = 3 });
        activeBlackKeys.Add(new { N = "Ab", Col = 9 });
        activeBlackKeys.Add(new { N = "Bb", Col = 11 });
    }

    foreach (var bk in activeBlackKeys) {
        double f = baseFreqs[bk.N] * multiplier;
        Button btn = new(bk.N);
        btn.StyleContext.AddClass("black-key");
        btn.SetSizeRequest(40, 100);
        btn.Valign = Align.End;
        btn.Clicked += (s, e) => RunDigitalBeep(f, 200);
        pianoGrid.Attach(btn, bk.Col, 0, 1, 1);
    }
    pianoGrid.ShowAll();
}

void OpenSettings() {
    Window setWin = new("Piano Settings");
    setWin.SetDefaultSize(350, 200);
    VBox setBox = new(false, 10) { BorderWidth = 15 };
    
    HBox octBox = new(false, 5);
    octBox.PackStart(new Label("Set Octave:"), false, false, 5);
    for (int i = 1; i <= 7; i++) {
        int val = i;
        Button b = new(i.ToString());
        b.Clicked += (s, e) => { currentOctave = val; BuildPiano(); };
        octBox.PackStart(b, true, true, 0);
    }

    HBox majBox = new(false, 5);
    majBox.PackStart(new Label("What Major:"), false, false, 5);
    Button cBtn = new("C"); cBtn.Clicked += (s, e) => { currentMajor = "C"; BuildPiano(); };
    Button bBtn = new("B"); bBtn.Clicked += (s, e) => { currentMajor = "B"; BuildPiano(); };
    Button nBtn = new("None"); nBtn.Clicked += (s, e) => { currentMajor = "None"; BuildPiano(); };

    majBox.PackStart(cBtn, true, true, 0);
    majBox.PackStart(bBtn, true, true, 0);
    majBox.PackStart(nBtn, true, true, 0);

    setBox.PackStart(octBox, false, false, 5);
    setBox.PackStart(majBox, false, false, 5);
    setWin.Add(setBox);
    setWin.ShowAll();
}

void RunDigitalBeep(double frequency, int lengthMs) {
    try {
        // Generates a digital sine wave through your main audio output
        double duration = lengthMs / 1000.0;
        string args = $"-nodisp -autoexit -f lavfi -i \"sine=frequency={frequency}:duration={duration}\"";
        
        Process.Start(new ProcessStartInfo("ffplay", args) {
            CreateNoWindow = true,
            UseShellExecute = false
        });
    } catch {
        // Fallback to system bell if ffplay is missing
        Gdk.Display.Default.Beep();
=======
using Gtk;
using System.Collections.Generic;
using System.Diagnostics;

namespace BeepPiano;

class Program
{
    private static int _currentOctave = 4;
    private static readonly Dictionary<string, double> _noteMap = new()
    {
        { "C", 261.63 }, { "C#", 277.18 }, { "Db", 277.18 }, { "D", 293.66 }, 
        { "Eb", 311.13 }, { "E", 329.63 }, { "F", 349.23 }, { "F#", 369.99 }, 
        { "Gb", 369.99 }, { "G", 392.00 }, { "G#", 415.30 }, { "Ab", 415.30 }, 
        { "A", 440.00 }, { "Bb", 466.16 }, { "B", 493.88 }
    };

    [STAThread]
    public static void Main(string[] args)
    {
        Application.Init();
        var win = new Window("BeepPiano - GNOME 50");
        win.SetDefaultSize(700, 450);
        win.DeleteEvent += (s, e) => Application.Quit();

        var mainVBox = new VBox(false, 10);

        // --- 1. SETTINGS BUTTON ---
        var header = new HBox(false, 0);
        var settingsBtn = new Button("⚙️ Settings");
        settingsBtn.Clicked += (s, e) => OpenSettings();
        header.PackEnd(settingsBtn, false, false, 10);
        mainVBox.PackStart(header, false, false, 5);

        // --- 2. UPPER LAYER (Special Scale Notes) ---
        // B Major & C Major sharps/flats requested: Db, Eb, Ab, Bb, C#, F#, G#
        var upperLabel = new Label("Scale Highlights (B Major / C Major)");
        mainVBox.PackStart(upperLabel, false, false, 0);

        var upperHBox = new HBox(true, 5);
        string[] specials = { "Db", "Eb", "Ab", "Bb", "C#", "F#", "G#" };
        foreach (var note in specials)
        {
            var btn = new Button(note);
            string n = note;
            btn.Clicked += (s, e) => PlayNote(n);
            upperHBox.Add(btn);
        }
        mainVBox.PackStart(upperHBox, false, false, 5);

        // --- 3. LOWER LAYER (Normal White Keys) ---
        var lowerHBox = new HBox(true, 2);
        string[] whites = { "C", "D", "E", "F", "G", "A", "B" };
        foreach (var note in whites)
        {
            var btn = new Button(note);
            btn.HeightRequest = 120;
            string n = note;
            btn.Clicked += (s, e) => PlayNote(n);
            lowerHBox.Add(btn);
        }
        mainVBox.PackStart(lowerHBox, true, true, 5);

        win.Add(mainVBox);
        win.ShowAll();
        Application.Run();
    }

    private static void OpenSettings()
    {
        var settingsWin = new Window("Piano Settings");
        settingsWin.SetDefaultSize(300, 200);
        var sVBox = new VBox(false, 10);

        sVBox.PackStart(new Label("Select Octave (1-7):"), false, false, 5);
        var octHBox = new HBox(true, 2);
        for (int i = 1; i <= 7; i++)
        {
            var btn = new Button(i.ToString());
            int val = i;
            btn.Clicked += (s, e) => {
                _currentOctave = val;
                settingsWin.Destroy();
            };
            octHBox.Add(btn);
        }
        sVBox.PackStart(octHBox, false, false, 5);

        settingsWin.Add(sVBox);
        settingsWin.ShowAll();
    }

    private static void PlayNote(string note)
    {
        if (_noteMap.TryGetValue(note, out double baseFreq))
        {
            double frequency = baseFreq * Math.Pow(2, _currentOctave - 4);
            
            // Uses 'play' for a 0.2s burst that cuts off cleanly
            ProcessStartInfo psi = new ProcessStartInfo {
                FileName = "play",
                Arguments = $"-q -n synth 0.2 sine {frequency}",
                UseShellExecute = false,
                CreateNoWindow = true
            };
            Process.Start(psi);
        }
>>>>>>> 862b5fd (Restoring repo connection and updating code)
    }
}