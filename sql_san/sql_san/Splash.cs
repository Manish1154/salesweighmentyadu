using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace sql_san
{
	public class Splash : Form
	{
		private System.Windows.Forms.Timer fadeTimer;

		internal static Splash Instance;

		internal static Thread splashThread;

		static Splash()
		{
			Splash.Instance = null;
			Splash.splashThread = null;
		}

		public Splash()
		{
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.TopMost = true;
			base.ShowInTaskbar = false;
			this.BackColor = Color.Fuchsia;
			base.TransparencyKey = Color.Fuchsia;
		}

		public static void closesplash()
		{
			Splash.Instance.Close();
		}

		public static void Fadeout()
		{
			if (Splash.Instance != null)
			{
				Splash.Instance.BeginInvoke(new MethodInvoker(Splash.Instance.Close));
				Application.DoEvents();
			}
		}

		private void FadeoutTick(object sender, EventArgs e)
		{
			base.Close();
		}

		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.ClientSize = new System.Drawing.Size(599, 380);
			base.Name = "Splash";
			base.Load += new EventHandler(this.Splash_Load);
			base.ResumeLayout(false);
		}

		protected override void OnClick(EventArgs e)
		{
			base.Close();
		}

		protected override void OnClosing(CancelEventArgs e)
		{
			base.OnClosing(e);
			if (this.fadeTimer.Interval == 1)
			{
				e.Cancel = false;
			}
			else if (Application.OpenForms.Count > 1)
			{
				if (base.Opacity <= 0)
				{
					e.Cancel = false;
					this.fadeTimer.Stop();
					Splash.Instance = null;
				}
				else
				{
					e.Cancel = true;
					Splash opacity = this;
					opacity.Opacity = opacity.Opacity - 0.05;
					this.fadeTimer.Tick -= new EventHandler(this.FadeoutTick);
					this.fadeTimer.Tick += new EventHandler(this.FadeoutTick);
					this.fadeTimer.Start();
				}
			}
			else if (base.Opacity <= 0)
			{
				e.Cancel = false;
				Splash.Instance = null;
			}
			else
			{
				Thread.Sleep(this.fadeTimer.Interval);
				Splash instance = Splash.Instance;
				instance.Opacity = instance.Opacity - 0.05;
				base.Close();
			}
		}

		public static void ShowSplash()
		{
			Splash.ShowSplash(0);
		}

		public static void ShowSplash(int fadeinTime)
		{
			if (Splash.Instance == null)
			{
				Splash.Instance = new Splash()
				{
					Opacity = 0
				};
				Splash.Instance.Show();
				Application.DoEvents();
				if (fadeinTime <= 0)
				{
					Splash.Instance.fadeTimer.Interval = 1;
				}
				else
				{
					int num = (int)Math.Round((double)fadeinTime / 20);
					for (int i = 0; i <= fadeinTime; i += num)
					{
						Thread.Sleep(num);
						Splash instance = Splash.Instance;
						instance.Opacity = instance.Opacity + 0.05;
					}
				}
				Splash.Instance.Opacity = 1;
			}
		}

		private void Splash_Load(object sender, EventArgs e)
		{
		}
	}
}