using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000112 RID: 274
	public class ApplicationContext : IDisposable
	{
		// Token: 0x06000602 RID: 1538 RVA: 0x00011883 File Offset: 0x0000FA83
		public ApplicationContext() : this(null)
		{
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0001188C File Offset: 0x0000FA8C
		public ApplicationContext(Form mainForm)
		{
			this.MainForm = mainForm;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0001189C File Offset: 0x0000FA9C
		~ApplicationContext()
		{
			this.Dispose(false);
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x000118CC File Offset: 0x0000FACC
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x000118D4 File Offset: 0x0000FAD4
		public Form MainForm
		{
			get
			{
				return this.mainForm;
			}
			set
			{
				EventHandler value2 = new EventHandler(this.OnMainFormDestroy);
				if (this.mainForm != null)
				{
					this.mainForm.HandleDestroyed -= value2;
				}
				this.mainForm = value;
				if (this.mainForm != null)
				{
					this.mainForm.HandleDestroyed += value2;
				}
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x0001191D File Offset: 0x0000FB1D
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x00011925 File Offset: 0x0000FB25
		[SRCategory("CatData")]
		[Localizable(false)]
		[Bindable(true)]
		[SRDescription("ControlTagDescr")]
		[DefaultValue(null)]
		[TypeConverter(typeof(StringConverter))]
		public object Tag
		{
			get
			{
				return this.userData;
			}
			set
			{
				this.userData = value;
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000609 RID: 1545 RVA: 0x00011930 File Offset: 0x0000FB30
		// (remove) Token: 0x0600060A RID: 1546 RVA: 0x00011968 File Offset: 0x0000FB68
		public event EventHandler ThreadExit;

		// Token: 0x0600060B RID: 1547 RVA: 0x0001199D File Offset: 0x0000FB9D
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x000119AC File Offset: 0x0000FBAC
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.mainForm != null)
			{
				if (!this.mainForm.IsDisposed)
				{
					this.mainForm.Dispose();
				}
				this.mainForm = null;
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x000119D8 File Offset: 0x0000FBD8
		public void ExitThread()
		{
			this.ExitThreadCore();
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x000119E0 File Offset: 0x0000FBE0
		protected virtual void ExitThreadCore()
		{
			if (this.ThreadExit != null)
			{
				this.ThreadExit(this, EventArgs.Empty);
			}
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x000119D8 File Offset: 0x0000FBD8
		protected virtual void OnMainFormClosed(object sender, EventArgs e)
		{
			this.ExitThreadCore();
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x000119FC File Offset: 0x0000FBFC
		private void OnMainFormDestroy(object sender, EventArgs e)
		{
			Form form = (Form)sender;
			if (!form.RecreatingHandle)
			{
				form.HandleDestroyed -= this.OnMainFormDestroy;
				this.OnMainFormClosed(sender, e);
			}
		}

		// Token: 0x04000537 RID: 1335
		private Form mainForm;

		// Token: 0x04000538 RID: 1336
		private object userData;
	}
}
