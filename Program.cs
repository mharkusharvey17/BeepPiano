using System;
using Gtk;
using System.Diagnostics;
using System.Collections.Generic;

class BeepPiano : Window {
    private int octave = 4;
    private Label scaleLabel;
    private Dictionary<string, Button> noteButtons = new Dictionary<string, Button>();

    public BeepPiano() : base("BeepPiano 🎹") {
        SetDefaultSize(450, 350);
        SetPosition(WindowPosition.Center);
        DeleteEvent += delegate { Application.Quit(); };

        VBox vbox = new VBox(false, 10);
        
        // Header Section
        HBox settingsBox = new HBox(false, 5);
        SpinButton octaveSpin = new SpinButton(0, 8, 1) { Value = 4 };
        octaveSpin.ValueChanged += (s, e) => octave = (int)octaveSpin.Value;
        scaleLabel = new Label("Scale: Chromatic");
        settingsBox.PackStart(new Label("  Octave:"), false, false, 5);
        settingsBox.PackStart(octaveSpin, false, false, 5);
        settingsBox.PackStart(scaleLabel, true, true, 5);
        vbox.PackStart(settingsBox, false, false, 5);

        // Scale Switcher
        HBox scaleBtns = new HBox(true, 5);
        string[] scales = { "Reset", "DbMajor", "BMajor" };
        foreach (var s in scales) {
            Button btn = new Button(s);
            btn.Clicked += (sender, e) => SetScale(s);
            scaleBtns.PackStart(btn, true, true, 2);
        }
        vbox.PackStart(scaleBtns, false, false, 5);

        // Piano Grid
        Table grid = new Table(2, 7, true);
        string[] row1 = { "C", "D", "E", "F", "G", "A", "B" };
        string[] row2 = { "C#", "D#", "", "F#", "G#", "A#", "" };

        AddButtons(grid, row1, 0);
        AddButtons(grid, row2, 1);
        
        vbox.PackStart(grid, true, true, 10);
        Add(vbox);
        ShowAll();
    }

    void AddButtons(Table table, string[] notes, uint row) {
        for (uint i = 0; i < notes.Length; i++) {
            if (string.IsNullOrEmpty(notes[i])) continue;
            Button b = new Button(notes[i]);
            string originalNote = notes[i];
            b.Clicked += (s, e) => PlaySound(originalNote);
            noteButtons[originalNote] = b;
            table.Attach(b, i, i + 1, row, row + 1);
        }
    }

    void SetScale(string scale) {
        scaleLabel.Text = "Scale: " + scale;
        if (scale == "BMajor") {
            // B Major uses 5 sharps
            noteButtons["C#"].Label = "C#";
            noteButtons["D#"].Label = "D#";
            noteButtons["F#"].Label = "F#";
            noteButtons["G#"].Label = "G#";
            noteButtons["A#"].Label = "A#";
        } else if (scale == "DbMajor") {
            // Db Major uses 5 flats
            noteButtons["C#"].Label = "Db";
            noteButtons["D#"].Label = "Eb";
            noteButtons["F#"].Label = "Gb";
            noteButtons["G#"].Label = "Ab";
            noteButtons["A#"].Label = "Bb";
        } else {
            // Reset to default
            scaleLabel.Text = "Scale: Chromatic";
            noteButtons["C#"].Label = "C#";
            noteButtons["D#"].Label = "D#";
            noteButtons["F#"].Label = "F#";
            noteButtons["G#"].Label = "G#";
            noteButtons["A#"].Label = "A#";
        }
    }

    void PlaySound(string note) {
        Dictionary<string, double> freqs = new Dictionary<string, double> {
            {"C", 16.35}, {"C#", 17.32}, {"D", 18.35}, {"D#", 19.45}, {"E", 20.60},
            {"F", 21.83}, {"F#", 23.12}, {"G", 24.50}, {"G#", 25.96}, {"A", 27.50},
            {"A#", 29.14}, {"B", 30.87}
        };
        double f = freqs[note] * Math.Pow(2, octave);
        Process.Start("/app/bin/sox", $"-q -n -d synth 0.4 sine {f}");
    }

    public static void Main() {
        Application.Init();
        new BeepPiano();
        Application.Run();
    }
}
