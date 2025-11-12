using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

class FoxyApp : Form
{
    NotifyIcon trayIcon;
    System.Windows.Forms.Timer timer;
    Random rand = new Random();

    public FoxyApp()
    {
        this.WindowState = FormWindowState.Minimized;
        this.ShowInTaskbar = false;

        trayIcon = new NotifyIcon();
        trayIcon.Icon = SystemIcons.Application;
        trayIcon.Visible = true;
        trayIcon.Text = "Foxy Jumpscare";

        var menu = new ContextMenuStrip();
        menu.Items.Add("Выход", null, (s, e) => { Application.Exit(); });
        trayIcon.ContextMenuStrip = menu;

        timer = new System.Windows.Forms.Timer();
        timer.Interval = 1000;
        timer.Tick += Timer_Tick;
        timer.Start();
    }

    void Timer_Tick(object sender, EventArgs e)
    {
        if (rand.Next(1000) == 0)
        {
            ShowJumpscare();
        }
    }

    void ShowJumpscare()
    {
        Form scare = new Form();
        scare.FormBorderStyle = FormBorderStyle.None;
        scare.WindowState = FormWindowState.Maximized;
        scare.TopMost = true;
        scare.BackColor = Color.Black;

        // GIF как фон
        PictureBox gif = new PictureBox();
        gif.Dock = DockStyle.Fill;
        gif.Image = Image.FromFile("foxy.gif");
        gif.SizeMode = PictureBoxSizeMode.StretchImage;
        scare.Controls.Add(gif);

        // WAV (SoundPlayer)
        try
        {
            SoundPlayer player = new SoundPlayer("foxy.wav");
            player.Play();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка при воспроизведении звука: " + ex.Message);
        }

        // Таймер закрытия через 2 секунды
        System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
        t.Interval = 750;
        t.Tick += (s, e) => { scare.Close(); t.Stop(); };
        t.Start();

        scare.Show();
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new FoxyApp());
    }
}
