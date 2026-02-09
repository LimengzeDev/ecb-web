using System;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;

namespace System.Drawing.Printing
{
	// Token: 0x02000061 RID: 97
	[ToolboxItemFilter("System.Drawing.Printing")]
	[DefaultProperty("DocumentName")]
	[SRDescription("PrintDocumentDesc")]
	[DefaultEvent("PrintPage")]
	public class PrintDocument : Component
	{
		// Token: 0x06000778 RID: 1912 RVA: 0x0001E6CA File Offset: 0x0001C8CA
		public PrintDocument()
		{
			this.defaultPageSettings = new PageSettings(this.printerSettings);
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x0001E6F9 File Offset: 0x0001C8F9
		// (set) Token: 0x0600077A RID: 1914 RVA: 0x0001E701 File Offset: 0x0001C901
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("PDOCdocumentPageSettingsDescr")]
		public PageSettings DefaultPageSettings
		{
			get
			{
				return this.defaultPageSettings;
			}
			set
			{
				if (value == null)
				{
					value = new PageSettings();
				}
				this.defaultPageSettings = value;
				this.userSetPageSettings = true;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x0001E71B File Offset: 0x0001C91B
		// (set) Token: 0x0600077C RID: 1916 RVA: 0x0001E723 File Offset: 0x0001C923
		[DefaultValue("document")]
		[SRDescription("PDOCdocumentNameDescr")]
		public string DocumentName
		{
			get
			{
				return this.documentName;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				this.documentName = value;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x0001E736 File Offset: 0x0001C936
		// (set) Token: 0x0600077E RID: 1918 RVA: 0x0001E73E File Offset: 0x0001C93E
		[DefaultValue(false)]
		[SRDescription("PDOCoriginAtMarginsDescr")]
		public bool OriginAtMargins
		{
			get
			{
				return this.originAtMargins;
			}
			set
			{
				this.originAtMargins = value;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x0001E748 File Offset: 0x0001C948
		// (set) Token: 0x06000780 RID: 1920 RVA: 0x0001E828 File Offset: 0x0001CA28
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("PDOCprintControllerDescr")]
		public PrintController PrintController
		{
			get
			{
				IntSecurity.SafePrinting.Demand();
				if (this.printController == null)
				{
					this.printController = new StandardPrintController();
					new ReflectionPermission(PermissionState.Unrestricted).Assert();
					try
					{
						Type type = Type.GetType("System.Windows.Forms.PrintControllerWithStatusDialog, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");
						this.printController = (PrintController)Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, new object[]
						{
							this.printController
						}, null);
					}
					catch (TypeLoadException)
					{
					}
					catch (TargetInvocationException)
					{
					}
					catch (MissingMethodException)
					{
					}
					catch (MethodAccessException)
					{
					}
					catch (MemberAccessException)
					{
					}
					catch (FileNotFoundException)
					{
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				return this.printController;
			}
			set
			{
				IntSecurity.SafePrinting.Demand();
				this.printController = value;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000781 RID: 1921 RVA: 0x0001E83B File Offset: 0x0001CA3B
		// (set) Token: 0x06000782 RID: 1922 RVA: 0x0001E843 File Offset: 0x0001CA43
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("PDOCprinterSettingsDescr")]
		public PrinterSettings PrinterSettings
		{
			get
			{
				return this.printerSettings;
			}
			set
			{
				if (value == null)
				{
					value = new PrinterSettings();
				}
				this.printerSettings = value;
				if (!this.userSetPageSettings)
				{
					this.defaultPageSettings = this.printerSettings.DefaultPageSettings;
				}
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000783 RID: 1923 RVA: 0x0001E86F File Offset: 0x0001CA6F
		// (remove) Token: 0x06000784 RID: 1924 RVA: 0x0001E888 File Offset: 0x0001CA88
		[SRDescription("PDOCbeginPrintDescr")]
		public event PrintEventHandler BeginPrint
		{
			add
			{
				this.beginPrintHandler = (PrintEventHandler)Delegate.Combine(this.beginPrintHandler, value);
			}
			remove
			{
				this.beginPrintHandler = (PrintEventHandler)Delegate.Remove(this.beginPrintHandler, value);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000785 RID: 1925 RVA: 0x0001E8A1 File Offset: 0x0001CAA1
		// (remove) Token: 0x06000786 RID: 1926 RVA: 0x0001E8BA File Offset: 0x0001CABA
		[SRDescription("PDOCendPrintDescr")]
		public event PrintEventHandler EndPrint
		{
			add
			{
				this.endPrintHandler = (PrintEventHandler)Delegate.Combine(this.endPrintHandler, value);
			}
			remove
			{
				this.endPrintHandler = (PrintEventHandler)Delegate.Remove(this.endPrintHandler, value);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000787 RID: 1927 RVA: 0x0001E8D3 File Offset: 0x0001CAD3
		// (remove) Token: 0x06000788 RID: 1928 RVA: 0x0001E8EC File Offset: 0x0001CAEC
		[SRDescription("PDOCprintPageDescr")]
		public event PrintPageEventHandler PrintPage
		{
			add
			{
				this.printPageHandler = (PrintPageEventHandler)Delegate.Combine(this.printPageHandler, value);
			}
			remove
			{
				this.printPageHandler = (PrintPageEventHandler)Delegate.Remove(this.printPageHandler, value);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000789 RID: 1929 RVA: 0x0001E905 File Offset: 0x0001CB05
		// (remove) Token: 0x0600078A RID: 1930 RVA: 0x0001E91E File Offset: 0x0001CB1E
		[SRDescription("PDOCqueryPageSettingsDescr")]
		public event QueryPageSettingsEventHandler QueryPageSettings
		{
			add
			{
				this.queryHandler = (QueryPageSettingsEventHandler)Delegate.Combine(this.queryHandler, value);
			}
			remove
			{
				this.queryHandler = (QueryPageSettingsEventHandler)Delegate.Remove(this.queryHandler, value);
			}
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x0001E937 File Offset: 0x0001CB37
		internal void _OnBeginPrint(PrintEventArgs e)
		{
			this.OnBeginPrint(e);
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x0001E940 File Offset: 0x0001CB40
		protected virtual void OnBeginPrint(PrintEventArgs e)
		{
			if (this.beginPrintHandler != null)
			{
				this.beginPrintHandler(this, e);
			}
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x0001E957 File Offset: 0x0001CB57
		internal void _OnEndPrint(PrintEventArgs e)
		{
			this.OnEndPrint(e);
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x0001E960 File Offset: 0x0001CB60
		protected virtual void OnEndPrint(PrintEventArgs e)
		{
			if (this.endPrintHandler != null)
			{
				this.endPrintHandler(this, e);
			}
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x0001E977 File Offset: 0x0001CB77
		internal void _OnPrintPage(PrintPageEventArgs e)
		{
			this.OnPrintPage(e);
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x0001E980 File Offset: 0x0001CB80
		protected virtual void OnPrintPage(PrintPageEventArgs e)
		{
			if (this.printPageHandler != null)
			{
				this.printPageHandler(this, e);
			}
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x0001E997 File Offset: 0x0001CB97
		internal void _OnQueryPageSettings(QueryPageSettingsEventArgs e)
		{
			this.OnQueryPageSettings(e);
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x0001E9A0 File Offset: 0x0001CBA0
		protected virtual void OnQueryPageSettings(QueryPageSettingsEventArgs e)
		{
			if (this.queryHandler != null)
			{
				this.queryHandler(this, e);
			}
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0001E9B8 File Offset: 0x0001CBB8
		public void Print()
		{
			if (!this.PrinterSettings.IsDefaultPrinter && !this.PrinterSettings.PrintDialogDisplayed)
			{
				IntSecurity.AllPrinting.Demand();
			}
			PrintController printController = this.PrintController;
			printController.Print(this);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0001E9F7 File Offset: 0x0001CBF7
		public override string ToString()
		{
			return "[PrintDocument " + this.DocumentName + "]";
		}

		// Token: 0x040006BF RID: 1727
		private string documentName = "document";

		// Token: 0x040006C0 RID: 1728
		private PrintEventHandler beginPrintHandler;

		// Token: 0x040006C1 RID: 1729
		private PrintEventHandler endPrintHandler;

		// Token: 0x040006C2 RID: 1730
		private PrintPageEventHandler printPageHandler;

		// Token: 0x040006C3 RID: 1731
		private QueryPageSettingsEventHandler queryHandler;

		// Token: 0x040006C4 RID: 1732
		private PrinterSettings printerSettings = new PrinterSettings();

		// Token: 0x040006C5 RID: 1733
		private PageSettings defaultPageSettings;

		// Token: 0x040006C6 RID: 1734
		private PrintController printController;

		// Token: 0x040006C7 RID: 1735
		private bool originAtMargins;

		// Token: 0x040006C8 RID: 1736
		private bool userSetPageSettings;
	}
}
