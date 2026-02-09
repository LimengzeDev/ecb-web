using System;
using System.Collections;
using System.ComponentModel;
using System.Text;

namespace System.Configuration.Install
{
	// Token: 0x0200000E RID: 14
	[DefaultEvent("AfterInstall")]
	public class Installer : Component
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00003914 File Offset: 0x00001B14
		// (set) Token: 0x0600004C RID: 76 RVA: 0x0000391C File Offset: 0x00001B1C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public InstallContext Context
		{
			get
			{
				return this.context;
			}
			set
			{
				this.context = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00003928 File Offset: 0x00001B28
		[ResDescription("Desc_Installer_HelpText")]
		public virtual string HelpText
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this.Installers.Count; i++)
				{
					string helpText = this.Installers[i].HelpText;
					if (helpText.Length > 0)
					{
						stringBuilder.Append("\r\n");
						stringBuilder.Append(helpText);
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00003986 File Offset: 0x00001B86
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public InstallerCollection Installers
		{
			get
			{
				if (this.installers == null)
				{
					this.installers = new InstallerCollection(this);
				}
				return this.installers;
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000039A4 File Offset: 0x00001BA4
		internal bool InstallerTreeContains(Installer target)
		{
			if (this.Installers.Contains(target))
			{
				return true;
			}
			foreach (object obj in this.Installers)
			{
				Installer installer = (Installer)obj;
				if (installer.InstallerTreeContains(target))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00003A18 File Offset: 0x00001C18
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00003A20 File Offset: 0x00001C20
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(InstallerParentConverter))]
		[ResDescription("Desc_Installer_Parent")]
		public Installer Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				if (value == this)
				{
					throw new InvalidOperationException(Res.GetString("InstallBadParent"));
				}
				if (value == this.parent)
				{
					return;
				}
				if (value != null && this.InstallerTreeContains(value))
				{
					throw new InvalidOperationException(Res.GetString("InstallRecursiveParent"));
				}
				if (this.parent != null)
				{
					int num = this.parent.Installers.IndexOf(this);
					if (num != -1)
					{
						this.parent.Installers.RemoveAt(num);
					}
				}
				this.parent = value;
				if (this.parent != null && !this.parent.Installers.Contains(this))
				{
					this.parent.Installers.Add(this);
				}
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000052 RID: 82 RVA: 0x00003ACA File Offset: 0x00001CCA
		// (remove) Token: 0x06000053 RID: 83 RVA: 0x00003AE3 File Offset: 0x00001CE3
		public event InstallEventHandler Committed
		{
			add
			{
				this.afterCommitHandler = (InstallEventHandler)Delegate.Combine(this.afterCommitHandler, value);
			}
			remove
			{
				this.afterCommitHandler = (InstallEventHandler)Delegate.Remove(this.afterCommitHandler, value);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000054 RID: 84 RVA: 0x00003AFC File Offset: 0x00001CFC
		// (remove) Token: 0x06000055 RID: 85 RVA: 0x00003B15 File Offset: 0x00001D15
		public event InstallEventHandler AfterInstall
		{
			add
			{
				this.afterInstallHandler = (InstallEventHandler)Delegate.Combine(this.afterInstallHandler, value);
			}
			remove
			{
				this.afterInstallHandler = (InstallEventHandler)Delegate.Remove(this.afterInstallHandler, value);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000056 RID: 86 RVA: 0x00003B2E File Offset: 0x00001D2E
		// (remove) Token: 0x06000057 RID: 87 RVA: 0x00003B47 File Offset: 0x00001D47
		public event InstallEventHandler AfterRollback
		{
			add
			{
				this.afterRollbackHandler = (InstallEventHandler)Delegate.Combine(this.afterRollbackHandler, value);
			}
			remove
			{
				this.afterRollbackHandler = (InstallEventHandler)Delegate.Remove(this.afterRollbackHandler, value);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000058 RID: 88 RVA: 0x00003B60 File Offset: 0x00001D60
		// (remove) Token: 0x06000059 RID: 89 RVA: 0x00003B79 File Offset: 0x00001D79
		public event InstallEventHandler AfterUninstall
		{
			add
			{
				this.afterUninstallHandler = (InstallEventHandler)Delegate.Combine(this.afterUninstallHandler, value);
			}
			remove
			{
				this.afterUninstallHandler = (InstallEventHandler)Delegate.Remove(this.afterUninstallHandler, value);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600005A RID: 90 RVA: 0x00003B92 File Offset: 0x00001D92
		// (remove) Token: 0x0600005B RID: 91 RVA: 0x00003BAB File Offset: 0x00001DAB
		public event InstallEventHandler Committing
		{
			add
			{
				this.beforeCommitHandler = (InstallEventHandler)Delegate.Combine(this.beforeCommitHandler, value);
			}
			remove
			{
				this.beforeCommitHandler = (InstallEventHandler)Delegate.Remove(this.beforeCommitHandler, value);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600005C RID: 92 RVA: 0x00003BC4 File Offset: 0x00001DC4
		// (remove) Token: 0x0600005D RID: 93 RVA: 0x00003BDD File Offset: 0x00001DDD
		public event InstallEventHandler BeforeInstall
		{
			add
			{
				this.beforeInstallHandler = (InstallEventHandler)Delegate.Combine(this.beforeInstallHandler, value);
			}
			remove
			{
				this.beforeInstallHandler = (InstallEventHandler)Delegate.Remove(this.beforeInstallHandler, value);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600005E RID: 94 RVA: 0x00003BF6 File Offset: 0x00001DF6
		// (remove) Token: 0x0600005F RID: 95 RVA: 0x00003C0F File Offset: 0x00001E0F
		public event InstallEventHandler BeforeRollback
		{
			add
			{
				this.beforeRollbackHandler = (InstallEventHandler)Delegate.Combine(this.beforeRollbackHandler, value);
			}
			remove
			{
				this.beforeRollbackHandler = (InstallEventHandler)Delegate.Remove(this.beforeRollbackHandler, value);
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000060 RID: 96 RVA: 0x00003C28 File Offset: 0x00001E28
		// (remove) Token: 0x06000061 RID: 97 RVA: 0x00003C41 File Offset: 0x00001E41
		public event InstallEventHandler BeforeUninstall
		{
			add
			{
				this.beforeUninstallHandler = (InstallEventHandler)Delegate.Combine(this.beforeUninstallHandler, value);
			}
			remove
			{
				this.beforeUninstallHandler = (InstallEventHandler)Delegate.Remove(this.beforeUninstallHandler, value);
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003C5C File Offset: 0x00001E5C
		public virtual void Commit(IDictionary savedState)
		{
			if (savedState == null)
			{
				throw new ArgumentException(Res.GetString("InstallNullParameter", new object[]
				{
					"savedState"
				}));
			}
			if (savedState["_reserved_lastInstallerAttempted"] == null || savedState["_reserved_nestedSavedStates"] == null)
			{
				throw new ArgumentException(Res.GetString("InstallDictionaryMissingValues", new object[]
				{
					"savedState"
				}));
			}
			Exception ex = null;
			try
			{
				this.OnCommitting(savedState);
			}
			catch (Exception ex2)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityWarning"), "OnCommitting", ex2);
				this.Context.LogMessage(Res.GetString("InstallCommitException"));
				ex = ex2;
			}
			int num = (int)savedState["_reserved_lastInstallerAttempted"];
			IDictionary[] array = (IDictionary[])savedState["_reserved_nestedSavedStates"];
			if (num + 1 != array.Length || num >= this.Installers.Count)
			{
				throw new ArgumentException(Res.GetString("InstallDictionaryCorrupted", new object[]
				{
					"savedState"
				}));
			}
			for (int i = 0; i < this.Installers.Count; i++)
			{
				this.Installers[i].Context = this.Context;
			}
			for (int j = 0; j <= num; j++)
			{
				try
				{
					this.Installers[j].Commit(array[j]);
				}
				catch (Exception ex3)
				{
					if (!this.IsWrappedException(ex3))
					{
						this.Context.LogMessage(Res.GetString("InstallLogCommitException", new object[]
						{
							this.Installers[j].ToString()
						}));
						Installer.LogException(ex3, this.Context);
						this.Context.LogMessage(Res.GetString("InstallCommitException"));
					}
					ex = ex3;
				}
			}
			savedState["_reserved_nestedSavedStates"] = array;
			savedState.Remove("_reserved_lastInstallerAttempted");
			try
			{
				this.OnCommitted(savedState);
			}
			catch (Exception ex4)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityWarning"), "OnCommitted", ex4);
				this.Context.LogMessage(Res.GetString("InstallCommitException"));
				ex = ex4;
			}
			if (ex != null)
			{
				Exception ex5 = ex;
				if (!this.IsWrappedException(ex))
				{
					ex5 = new InstallException(Res.GetString("InstallCommitException"), ex);
					ex5.Source = "WrappedExceptionSource";
				}
				throw ex5;
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003EC4 File Offset: 0x000020C4
		public virtual void Install(IDictionary stateSaver)
		{
			if (stateSaver == null)
			{
				throw new ArgumentException(Res.GetString("InstallNullParameter", new object[]
				{
					"stateSaver"
				}));
			}
			try
			{
				this.OnBeforeInstall(stateSaver);
			}
			catch (Exception ex)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityError"), "OnBeforeInstall", ex);
				throw new InvalidOperationException(Res.GetString("InstallEventException", new object[]
				{
					"OnBeforeInstall",
					base.GetType().FullName
				}), ex);
			}
			int num = -1;
			ArrayList arrayList = new ArrayList();
			try
			{
				for (int i = 0; i < this.Installers.Count; i++)
				{
					this.Installers[i].Context = this.Context;
				}
				for (int j = 0; j < this.Installers.Count; j++)
				{
					Installer installer = this.Installers[j];
					IDictionary dictionary = new Hashtable();
					try
					{
						num = j;
						installer.Install(dictionary);
					}
					finally
					{
						arrayList.Add(dictionary);
					}
				}
			}
			finally
			{
				stateSaver.Add("_reserved_lastInstallerAttempted", num);
				stateSaver.Add("_reserved_nestedSavedStates", arrayList.ToArray(typeof(IDictionary)));
			}
			try
			{
				this.OnAfterInstall(stateSaver);
			}
			catch (Exception ex2)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityError"), "OnAfterInstall", ex2);
				throw new InvalidOperationException(Res.GetString("InstallEventException", new object[]
				{
					"OnAfterInstall",
					base.GetType().FullName
				}), ex2);
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00004074 File Offset: 0x00002274
		internal static void LogException(Exception e, InstallContext context)
		{
			bool flag = true;
			while (e != null)
			{
				if (flag)
				{
					context.LogMessage(e.GetType().FullName + ": " + e.Message);
					flag = false;
				}
				else
				{
					context.LogMessage(Res.GetString("InstallLogInner", new object[]
					{
						e.GetType().FullName,
						e.Message
					}));
				}
				if (context.IsParameterTrue("showcallstack"))
				{
					context.LogMessage(e.StackTrace);
				}
				e = e.InnerException;
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000040FE File Offset: 0x000022FE
		private bool IsWrappedException(Exception e)
		{
			return e is InstallException && e.Source == "WrappedExceptionSource" && e.TargetSite.ReflectedType == typeof(Installer);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004136 File Offset: 0x00002336
		protected virtual void OnCommitted(IDictionary savedState)
		{
			if (this.afterCommitHandler != null)
			{
				this.afterCommitHandler(this, new InstallEventArgs(savedState));
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004152 File Offset: 0x00002352
		protected virtual void OnAfterInstall(IDictionary savedState)
		{
			if (this.afterInstallHandler != null)
			{
				this.afterInstallHandler(this, new InstallEventArgs(savedState));
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000416E File Offset: 0x0000236E
		protected virtual void OnAfterRollback(IDictionary savedState)
		{
			if (this.afterRollbackHandler != null)
			{
				this.afterRollbackHandler(this, new InstallEventArgs(savedState));
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000418A File Offset: 0x0000238A
		protected virtual void OnAfterUninstall(IDictionary savedState)
		{
			if (this.afterUninstallHandler != null)
			{
				this.afterUninstallHandler(this, new InstallEventArgs(savedState));
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000041A6 File Offset: 0x000023A6
		protected virtual void OnCommitting(IDictionary savedState)
		{
			if (this.beforeCommitHandler != null)
			{
				this.beforeCommitHandler(this, new InstallEventArgs(savedState));
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000041C2 File Offset: 0x000023C2
		protected virtual void OnBeforeInstall(IDictionary savedState)
		{
			if (this.beforeInstallHandler != null)
			{
				this.beforeInstallHandler(this, new InstallEventArgs(savedState));
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000041DE File Offset: 0x000023DE
		protected virtual void OnBeforeRollback(IDictionary savedState)
		{
			if (this.beforeRollbackHandler != null)
			{
				this.beforeRollbackHandler(this, new InstallEventArgs(savedState));
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000041FA File Offset: 0x000023FA
		protected virtual void OnBeforeUninstall(IDictionary savedState)
		{
			if (this.beforeUninstallHandler != null)
			{
				this.beforeUninstallHandler(this, new InstallEventArgs(savedState));
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004218 File Offset: 0x00002418
		public virtual void Rollback(IDictionary savedState)
		{
			if (savedState == null)
			{
				throw new ArgumentException(Res.GetString("InstallNullParameter", new object[]
				{
					"savedState"
				}));
			}
			if (savedState["_reserved_lastInstallerAttempted"] == null || savedState["_reserved_nestedSavedStates"] == null)
			{
				throw new ArgumentException(Res.GetString("InstallDictionaryMissingValues", new object[]
				{
					"savedState"
				}));
			}
			Exception ex = null;
			try
			{
				this.OnBeforeRollback(savedState);
			}
			catch (Exception ex2)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityWarning"), "OnBeforeRollback", ex2);
				this.Context.LogMessage(Res.GetString("InstallRollbackException"));
				ex = ex2;
			}
			int num = (int)savedState["_reserved_lastInstallerAttempted"];
			IDictionary[] array = (IDictionary[])savedState["_reserved_nestedSavedStates"];
			if (num + 1 != array.Length || num >= this.Installers.Count)
			{
				throw new ArgumentException(Res.GetString("InstallDictionaryCorrupted", new object[]
				{
					"savedState"
				}));
			}
			for (int i = this.Installers.Count - 1; i >= 0; i--)
			{
				this.Installers[i].Context = this.Context;
			}
			for (int j = num; j >= 0; j--)
			{
				try
				{
					this.Installers[j].Rollback(array[j]);
				}
				catch (Exception ex3)
				{
					if (!this.IsWrappedException(ex3))
					{
						this.Context.LogMessage(Res.GetString("InstallLogRollbackException", new object[]
						{
							this.Installers[j].ToString()
						}));
						Installer.LogException(ex3, this.Context);
						this.Context.LogMessage(Res.GetString("InstallRollbackException"));
					}
					ex = ex3;
				}
			}
			try
			{
				this.OnAfterRollback(savedState);
			}
			catch (Exception ex4)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityWarning"), "OnAfterRollback", ex4);
				this.Context.LogMessage(Res.GetString("InstallRollbackException"));
				ex = ex4;
			}
			if (ex != null)
			{
				Exception ex5 = ex;
				if (!this.IsWrappedException(ex))
				{
					ex5 = new InstallException(Res.GetString("InstallRollbackException"), ex);
					ex5.Source = "WrappedExceptionSource";
				}
				throw ex5;
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000446C File Offset: 0x0000266C
		public virtual void Uninstall(IDictionary savedState)
		{
			Exception ex = null;
			try
			{
				this.OnBeforeUninstall(savedState);
			}
			catch (Exception ex2)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityWarning"), "OnBeforeUninstall", ex2);
				this.Context.LogMessage(Res.GetString("InstallUninstallException"));
				ex = ex2;
			}
			IDictionary[] array;
			if (savedState != null)
			{
				array = (IDictionary[])savedState["_reserved_nestedSavedStates"];
				if (array == null || array.Length != this.Installers.Count)
				{
					throw new ArgumentException(Res.GetString("InstallDictionaryCorrupted", new object[]
					{
						"savedState"
					}));
				}
			}
			else
			{
				array = new IDictionary[this.Installers.Count];
			}
			for (int i = this.Installers.Count - 1; i >= 0; i--)
			{
				this.Installers[i].Context = this.Context;
			}
			for (int j = this.Installers.Count - 1; j >= 0; j--)
			{
				try
				{
					this.Installers[j].Uninstall(array[j]);
				}
				catch (Exception ex3)
				{
					if (!this.IsWrappedException(ex3))
					{
						this.Context.LogMessage(Res.GetString("InstallLogUninstallException", new object[]
						{
							this.Installers[j].ToString()
						}));
						Installer.LogException(ex3, this.Context);
						this.Context.LogMessage(Res.GetString("InstallUninstallException"));
					}
					ex = ex3;
				}
			}
			try
			{
				this.OnAfterUninstall(savedState);
			}
			catch (Exception ex4)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityWarning"), "OnAfterUninstall", ex4);
				this.Context.LogMessage(Res.GetString("InstallUninstallException"));
				ex = ex4;
			}
			if (ex != null)
			{
				Exception ex5 = ex;
				if (!this.IsWrappedException(ex))
				{
					ex5 = new InstallException(Res.GetString("InstallUninstallException"), ex);
					ex5.Source = "WrappedExceptionSource";
				}
				throw ex5;
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000466C File Offset: 0x0000286C
		private void WriteEventHandlerError(string severity, string eventName, Exception e)
		{
			this.Context.LogMessage(Res.GetString("InstallLogError", new object[]
			{
				severity,
				eventName,
				base.GetType().FullName
			}));
			Installer.LogException(e, this.Context);
		}

		// Token: 0x040000B6 RID: 182
		private InstallerCollection installers;

		// Token: 0x040000B7 RID: 183
		private InstallContext context;

		// Token: 0x040000B8 RID: 184
		internal Installer parent;

		// Token: 0x040000B9 RID: 185
		private InstallEventHandler afterCommitHandler;

		// Token: 0x040000BA RID: 186
		private InstallEventHandler afterInstallHandler;

		// Token: 0x040000BB RID: 187
		private InstallEventHandler afterRollbackHandler;

		// Token: 0x040000BC RID: 188
		private InstallEventHandler afterUninstallHandler;

		// Token: 0x040000BD RID: 189
		private InstallEventHandler beforeCommitHandler;

		// Token: 0x040000BE RID: 190
		private InstallEventHandler beforeInstallHandler;

		// Token: 0x040000BF RID: 191
		private InstallEventHandler beforeRollbackHandler;

		// Token: 0x040000C0 RID: 192
		private InstallEventHandler beforeUninstallHandler;

		// Token: 0x040000C1 RID: 193
		private const string wrappedExceptionSource = "WrappedExceptionSource";
	}
}
