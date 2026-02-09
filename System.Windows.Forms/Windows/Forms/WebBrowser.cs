using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Permissions;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x02000423 RID: 1059
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("Url")]
	[DefaultEvent("DocumentCompleted")]
	[Docking(DockingBehavior.AutoDock)]
	[SRDescription("DescriptionWebBrowser")]
	[Designer("System.Windows.Forms.Design.WebBrowserDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class WebBrowser : WebBrowserBase
	{
		// Token: 0x06004972 RID: 18802 RVA: 0x001328C0 File Offset: 0x00130AC0
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public WebBrowser() : base("8856f961-340a-11d0-a96b-00c04fd705a2")
		{
			this.CheckIfCreatedInIE();
			this.webBrowserState = new BitVector32(37);
			this.AllowNavigation = true;
		}

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x06004973 RID: 18803 RVA: 0x001328F2 File Offset: 0x00130AF2
		// (set) Token: 0x06004974 RID: 18804 RVA: 0x00132901 File Offset: 0x00130B01
		[SRDescription("WebBrowserAllowNavigationDescr")]
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		public bool AllowNavigation
		{
			get
			{
				return this.webBrowserState[64];
			}
			set
			{
				this.webBrowserState[64] = value;
				if (this.webBrowserEvent != null)
				{
					this.webBrowserEvent.AllowNavigation = value;
				}
			}
		}

		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x06004975 RID: 18805 RVA: 0x00132925 File Offset: 0x00130B25
		// (set) Token: 0x06004976 RID: 18806 RVA: 0x00132932 File Offset: 0x00130B32
		[SRDescription("WebBrowserAllowWebBrowserDropDescr")]
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		public bool AllowWebBrowserDrop
		{
			get
			{
				return this.AxIWebBrowser2.RegisterAsDropTarget;
			}
			set
			{
				if (value != this.AllowWebBrowserDrop)
				{
					this.AxIWebBrowser2.RegisterAsDropTarget = value;
					this.Refresh();
				}
			}
		}

		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x06004977 RID: 18807 RVA: 0x0013294F File Offset: 0x00130B4F
		// (set) Token: 0x06004978 RID: 18808 RVA: 0x0013295C File Offset: 0x00130B5C
		[SRDescription("WebBrowserScriptErrorsSuppressedDescr")]
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		public bool ScriptErrorsSuppressed
		{
			get
			{
				return this.AxIWebBrowser2.Silent;
			}
			set
			{
				if (value != this.ScriptErrorsSuppressed)
				{
					this.AxIWebBrowser2.Silent = value;
				}
			}
		}

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x06004979 RID: 18809 RVA: 0x00132973 File Offset: 0x00130B73
		// (set) Token: 0x0600497A RID: 18810 RVA: 0x00132981 File Offset: 0x00130B81
		[SRDescription("WebBrowserWebBrowserShortcutsEnabledDescr")]
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		public bool WebBrowserShortcutsEnabled
		{
			get
			{
				return this.webBrowserState[1];
			}
			set
			{
				this.webBrowserState[1] = value;
			}
		}

		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x0600497B RID: 18811 RVA: 0x00132990 File Offset: 0x00130B90
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool CanGoBack
		{
			get
			{
				return this.CanGoBackInternal;
			}
		}

		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x0600497C RID: 18812 RVA: 0x00132998 File Offset: 0x00130B98
		// (set) Token: 0x0600497D RID: 18813 RVA: 0x001329A6 File Offset: 0x00130BA6
		internal bool CanGoBackInternal
		{
			get
			{
				return this.webBrowserState[8];
			}
			set
			{
				if (value != this.CanGoBackInternal)
				{
					this.webBrowserState[8] = value;
					this.OnCanGoBackChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x0600497E RID: 18814 RVA: 0x001329C9 File Offset: 0x00130BC9
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool CanGoForward
		{
			get
			{
				return this.CanGoForwardInternal;
			}
		}

		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x0600497F RID: 18815 RVA: 0x001329D1 File Offset: 0x00130BD1
		// (set) Token: 0x06004980 RID: 18816 RVA: 0x001329E0 File Offset: 0x00130BE0
		internal bool CanGoForwardInternal
		{
			get
			{
				return this.webBrowserState[16];
			}
			set
			{
				if (value != this.CanGoForwardInternal)
				{
					this.webBrowserState[16] = value;
					this.OnCanGoForwardChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x06004981 RID: 18817 RVA: 0x00132A04 File Offset: 0x00130C04
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HtmlDocument Document
		{
			get
			{
				object document = this.AxIWebBrowser2.Document;
				if (document != null)
				{
					UnsafeNativeMethods.IHTMLDocument2 ihtmldocument = null;
					try
					{
						ihtmldocument = (document as UnsafeNativeMethods.IHTMLDocument2);
					}
					catch (InvalidCastException)
					{
					}
					if (ihtmldocument != null)
					{
						UnsafeNativeMethods.IHTMLLocation location = ihtmldocument.GetLocation();
						if (location != null)
						{
							string href = location.GetHref();
							if (!string.IsNullOrEmpty(href))
							{
								Uri url = new Uri(href);
								WebBrowser.EnsureUrlConnectPermission(url);
								return new HtmlDocument(this.ShimManager, ihtmldocument as UnsafeNativeMethods.IHTMLDocument);
							}
						}
					}
				}
				return null;
			}
		}

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x06004982 RID: 18818 RVA: 0x00132A7C File Offset: 0x00130C7C
		// (set) Token: 0x06004983 RID: 18819 RVA: 0x00132AD8 File Offset: 0x00130CD8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Stream DocumentStream
		{
			get
			{
				HtmlDocument document = this.Document;
				if (document == null)
				{
					return null;
				}
				UnsafeNativeMethods.IPersistStreamInit persistStreamInit = document.DomDocument as UnsafeNativeMethods.IPersistStreamInit;
				if (persistStreamInit == null)
				{
					return null;
				}
				MemoryStream memoryStream = new MemoryStream();
				UnsafeNativeMethods.IStream pstm = new UnsafeNativeMethods.ComStreamFromDataStream(memoryStream);
				persistStreamInit.Save(pstm, false);
				return new MemoryStream(memoryStream.GetBuffer(), 0, (int)memoryStream.Length, false);
			}
			set
			{
				this.documentStreamToSetOnLoad = value;
				try
				{
					this.webBrowserState[2] = true;
					this.Url = new Uri("about:blank");
				}
				finally
				{
					this.webBrowserState[2] = false;
				}
			}
		}

		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x06004984 RID: 18820 RVA: 0x00132B2C File Offset: 0x00130D2C
		// (set) Token: 0x06004985 RID: 18821 RVA: 0x00132B60 File Offset: 0x00130D60
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string DocumentText
		{
			get
			{
				Stream documentStream = this.DocumentStream;
				if (documentStream == null)
				{
					return "";
				}
				StreamReader streamReader = new StreamReader(documentStream);
				documentStream.Position = 0L;
				return streamReader.ReadToEnd();
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				MemoryStream memoryStream = new MemoryStream(value.Length);
				StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.UTF8);
				streamWriter.Write(value);
				streamWriter.Flush();
				memoryStream.Position = 0L;
				this.DocumentStream = memoryStream;
			}
		}

		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x06004986 RID: 18822 RVA: 0x00132BAC File Offset: 0x00130DAC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string DocumentTitle
		{
			get
			{
				HtmlDocument document = this.Document;
				string result;
				if (document == null)
				{
					result = this.AxIWebBrowser2.LocationName;
				}
				else
				{
					UnsafeNativeMethods.IHTMLDocument2 ihtmldocument = document.DomDocument as UnsafeNativeMethods.IHTMLDocument2;
					try
					{
						result = ihtmldocument.GetTitle();
					}
					catch (COMException)
					{
						result = "";
					}
				}
				return result;
			}
		}

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x06004987 RID: 18823 RVA: 0x00132C08 File Offset: 0x00130E08
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string DocumentType
		{
			get
			{
				string result = "";
				HtmlDocument document = this.Document;
				if (document != null)
				{
					UnsafeNativeMethods.IHTMLDocument2 ihtmldocument = document.DomDocument as UnsafeNativeMethods.IHTMLDocument2;
					try
					{
						result = ihtmldocument.GetMimeType();
					}
					catch (COMException)
					{
						result = "";
					}
				}
				return result;
			}
		}

		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x06004988 RID: 18824 RVA: 0x00132C5C File Offset: 0x00130E5C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebBrowserEncryptionLevel EncryptionLevel
		{
			get
			{
				if (this.Document == null)
				{
					this.encryptionLevel = WebBrowserEncryptionLevel.Unknown;
				}
				return this.encryptionLevel;
			}
		}

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x06004989 RID: 18825 RVA: 0x00132C79 File Offset: 0x00130E79
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsBusy
		{
			get
			{
				return !(this.Document == null) && this.AxIWebBrowser2.Busy;
			}
		}

		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x0600498A RID: 18826 RVA: 0x00132C96 File Offset: 0x00130E96
		[SRDescription("WebBrowserIsOfflineDescr")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsOffline
		{
			get
			{
				return this.AxIWebBrowser2.Offline;
			}
		}

		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x0600498B RID: 18827 RVA: 0x00132CA3 File Offset: 0x00130EA3
		// (set) Token: 0x0600498C RID: 18828 RVA: 0x00132CB1 File Offset: 0x00130EB1
		[SRDescription("WebBrowserIsWebBrowserContextMenuEnabledDescr")]
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		public bool IsWebBrowserContextMenuEnabled
		{
			get
			{
				return this.webBrowserState[4];
			}
			set
			{
				this.webBrowserState[4] = value;
			}
		}

		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x0600498D RID: 18829 RVA: 0x00132CC0 File Offset: 0x00130EC0
		// (set) Token: 0x0600498E RID: 18830 RVA: 0x00132CC8 File Offset: 0x00130EC8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public object ObjectForScripting
		{
			get
			{
				return this.objectForScripting;
			}
			set
			{
				if (value != null)
				{
					Type type = value.GetType();
					if (!Marshal.IsTypeVisibleFromCom(type))
					{
						throw new ArgumentException(SR.GetString("WebBrowserObjectForScriptingComVisibleOnly"));
					}
				}
				this.objectForScripting = value;
			}
		}

		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x0600498F RID: 18831 RVA: 0x0002057A File Offset: 0x0001E77A
		// (set) Token: 0x06004990 RID: 18832 RVA: 0x00020582 File Offset: 0x0001E782
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Padding Padding
		{
			get
			{
				return base.Padding;
			}
			set
			{
				base.Padding = value;
			}
		}

		// Token: 0x140003B8 RID: 952
		// (add) Token: 0x06004991 RID: 18833 RVA: 0x0002058B File Offset: 0x0001E78B
		// (remove) Token: 0x06004992 RID: 18834 RVA: 0x00020594 File Offset: 0x0001E794
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRCategory("CatLayout")]
		[SRDescription("ControlOnPaddingChangedDescr")]
		public new event EventHandler PaddingChanged
		{
			add
			{
				base.PaddingChanged += value;
			}
			remove
			{
				base.PaddingChanged -= value;
			}
		}

		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x06004993 RID: 18835 RVA: 0x00132CFE File Offset: 0x00130EFE
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebBrowserReadyState ReadyState
		{
			get
			{
				if (this.Document == null)
				{
					return WebBrowserReadyState.Uninitialized;
				}
				return this.AxIWebBrowser2.ReadyState;
			}
		}

		// Token: 0x17001224 RID: 4644
		// (get) Token: 0x06004994 RID: 18836 RVA: 0x00132D1B File Offset: 0x00130F1B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string StatusText
		{
			get
			{
				if (this.Document == null)
				{
					this.statusText = "";
				}
				return this.statusText;
			}
		}

		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x06004995 RID: 18837 RVA: 0x00132D3C File Offset: 0x00130F3C
		// (set) Token: 0x06004996 RID: 18838 RVA: 0x00132D80 File Offset: 0x00130F80
		[SRDescription("WebBrowserUrlDescr")]
		[Bindable(true)]
		[SRCategory("CatBehavior")]
		[TypeConverter(typeof(WebBrowserUriTypeConverter))]
		[DefaultValue(null)]
		public Uri Url
		{
			get
			{
				string locationURL = this.AxIWebBrowser2.LocationURL;
				if (string.IsNullOrEmpty(locationURL))
				{
					return null;
				}
				Uri result;
				try
				{
					result = new Uri(locationURL);
				}
				catch (UriFormatException)
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (value != null && value.ToString() == "")
				{
					value = null;
				}
				this.PerformNavigateHelper(this.ReadyNavigateToUrl(value), false, null, null, null);
			}
		}

		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x06004997 RID: 18839 RVA: 0x00132DB4 File Offset: 0x00130FB4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Version Version
		{
			get
			{
				string fileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "mshtml.dll");
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(fileName);
				return new Version(versionInfo.FileMajorPart, versionInfo.FileMinorPart, versionInfo.FileBuildPart, versionInfo.FilePrivatePart);
			}
		}

		// Token: 0x06004998 RID: 18840 RVA: 0x00132DF8 File Offset: 0x00130FF8
		public bool GoBack()
		{
			bool result = true;
			try
			{
				this.AxIWebBrowser2.GoBack();
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06004999 RID: 18841 RVA: 0x00132E34 File Offset: 0x00131034
		public bool GoForward()
		{
			bool result = true;
			try
			{
				this.AxIWebBrowser2.GoForward();
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
				result = false;
			}
			return result;
		}

		// Token: 0x0600499A RID: 18842 RVA: 0x00132E70 File Offset: 0x00131070
		public void GoHome()
		{
			this.AxIWebBrowser2.GoHome();
		}

		// Token: 0x0600499B RID: 18843 RVA: 0x00132E7D File Offset: 0x0013107D
		public void GoSearch()
		{
			this.AxIWebBrowser2.GoSearch();
		}

		// Token: 0x0600499C RID: 18844 RVA: 0x00132E8A File Offset: 0x0013108A
		public void Navigate(Uri url)
		{
			this.Url = url;
		}

		// Token: 0x0600499D RID: 18845 RVA: 0x00132E93 File Offset: 0x00131093
		public void Navigate(string urlString)
		{
			this.PerformNavigateHelper(this.ReadyNavigateToUrl(urlString), false, null, null, null);
		}

		// Token: 0x0600499E RID: 18846 RVA: 0x00132EA6 File Offset: 0x001310A6
		public void Navigate(Uri url, string targetFrameName)
		{
			this.PerformNavigateHelper(this.ReadyNavigateToUrl(url), false, targetFrameName, null, null);
		}

		// Token: 0x0600499F RID: 18847 RVA: 0x00132EB9 File Offset: 0x001310B9
		public void Navigate(string urlString, string targetFrameName)
		{
			this.PerformNavigateHelper(this.ReadyNavigateToUrl(urlString), false, targetFrameName, null, null);
		}

		// Token: 0x060049A0 RID: 18848 RVA: 0x00132ECC File Offset: 0x001310CC
		public void Navigate(Uri url, bool newWindow)
		{
			this.PerformNavigateHelper(this.ReadyNavigateToUrl(url), newWindow, null, null, null);
		}

		// Token: 0x060049A1 RID: 18849 RVA: 0x00132EDF File Offset: 0x001310DF
		public void Navigate(string urlString, bool newWindow)
		{
			this.PerformNavigateHelper(this.ReadyNavigateToUrl(urlString), newWindow, null, null, null);
		}

		// Token: 0x060049A2 RID: 18850 RVA: 0x00132EF2 File Offset: 0x001310F2
		public void Navigate(Uri url, string targetFrameName, byte[] postData, string additionalHeaders)
		{
			this.PerformNavigateHelper(this.ReadyNavigateToUrl(url), false, targetFrameName, postData, additionalHeaders);
		}

		// Token: 0x060049A3 RID: 18851 RVA: 0x00132F06 File Offset: 0x00131106
		public void Navigate(string urlString, string targetFrameName, byte[] postData, string additionalHeaders)
		{
			this.PerformNavigateHelper(this.ReadyNavigateToUrl(urlString), false, targetFrameName, postData, additionalHeaders);
		}

		// Token: 0x060049A4 RID: 18852 RVA: 0x00132F1C File Offset: 0x0013111C
		public void Print()
		{
			IntSecurity.DefaultPrinting.Demand();
			object obj = null;
			try
			{
				this.AxIWebBrowser2.ExecWB(NativeMethods.OLECMDID.OLECMDID_PRINT, NativeMethods.OLECMDEXECOPT.OLECMDEXECOPT_DONTPROMPTUSER, ref obj, IntPtr.Zero);
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x060049A5 RID: 18853 RVA: 0x00132F68 File Offset: 0x00131168
		public override void Refresh()
		{
			try
			{
				if (this.ShouldSerializeDocumentText())
				{
					string documentText = this.DocumentText;
					this.AxIWebBrowser2.Refresh();
					this.DocumentText = documentText;
				}
				else
				{
					this.AxIWebBrowser2.Refresh();
				}
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x060049A6 RID: 18854 RVA: 0x00132FC4 File Offset: 0x001311C4
		public void Refresh(WebBrowserRefreshOption opt)
		{
			object obj = opt;
			try
			{
				if (this.ShouldSerializeDocumentText())
				{
					string documentText = this.DocumentText;
					this.AxIWebBrowser2.Refresh2(ref obj);
					this.DocumentText = documentText;
				}
				else
				{
					this.AxIWebBrowser2.Refresh2(ref obj);
				}
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x17001227 RID: 4647
		// (get) Token: 0x060049A7 RID: 18855 RVA: 0x0013302C File Offset: 0x0013122C
		// (set) Token: 0x060049A8 RID: 18856 RVA: 0x0013303B File Offset: 0x0013123B
		[SRDescription("WebBrowserScrollBarsEnabledDescr")]
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		public bool ScrollBarsEnabled
		{
			get
			{
				return this.webBrowserState[32];
			}
			set
			{
				if (value != this.webBrowserState[32])
				{
					this.webBrowserState[32] = value;
					this.Refresh();
				}
			}
		}

		// Token: 0x060049A9 RID: 18857 RVA: 0x00133064 File Offset: 0x00131264
		public void ShowPageSetupDialog()
		{
			IntSecurity.SafePrinting.Demand();
			object obj = null;
			try
			{
				this.AxIWebBrowser2.ExecWB(NativeMethods.OLECMDID.OLECMDID_PAGESETUP, NativeMethods.OLECMDEXECOPT.OLECMDEXECOPT_PROMPTUSER, ref obj, IntPtr.Zero);
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x060049AA RID: 18858 RVA: 0x001330B0 File Offset: 0x001312B0
		public void ShowPrintDialog()
		{
			IntSecurity.SafePrinting.Demand();
			object obj = null;
			try
			{
				this.AxIWebBrowser2.ExecWB(NativeMethods.OLECMDID.OLECMDID_PRINT, NativeMethods.OLECMDEXECOPT.OLECMDEXECOPT_PROMPTUSER, ref obj, IntPtr.Zero);
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x060049AB RID: 18859 RVA: 0x001330FC File Offset: 0x001312FC
		public void ShowPrintPreviewDialog()
		{
			IntSecurity.SafePrinting.Demand();
			object obj = null;
			try
			{
				this.AxIWebBrowser2.ExecWB(NativeMethods.OLECMDID.OLECMDID_PRINTPREVIEW, NativeMethods.OLECMDEXECOPT.OLECMDEXECOPT_PROMPTUSER, ref obj, IntPtr.Zero);
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x060049AC RID: 18860 RVA: 0x00133148 File Offset: 0x00131348
		public void ShowPropertiesDialog()
		{
			object obj = null;
			try
			{
				this.AxIWebBrowser2.ExecWB(NativeMethods.OLECMDID.OLECMDID_PROPERTIES, NativeMethods.OLECMDEXECOPT.OLECMDEXECOPT_PROMPTUSER, ref obj, IntPtr.Zero);
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x060049AD RID: 18861 RVA: 0x0013318C File Offset: 0x0013138C
		public void ShowSaveAsDialog()
		{
			IntSecurity.FileDialogSaveFile.Demand();
			object obj = null;
			try
			{
				this.AxIWebBrowser2.ExecWB(NativeMethods.OLECMDID.OLECMDID_SAVEAS, NativeMethods.OLECMDEXECOPT.OLECMDEXECOPT_DODEFAULT, ref obj, IntPtr.Zero);
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x060049AE RID: 18862 RVA: 0x001331D8 File Offset: 0x001313D8
		public void Stop()
		{
			try
			{
				this.AxIWebBrowser2.Stop();
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x140003B9 RID: 953
		// (add) Token: 0x060049AF RID: 18863 RVA: 0x00133210 File Offset: 0x00131410
		// (remove) Token: 0x060049B0 RID: 18864 RVA: 0x00133248 File Offset: 0x00131448
		[Browsable(false)]
		[SRCategory("CatPropertyChanged")]
		[SRDescription("WebBrowserCanGoBackChangedDescr")]
		public event EventHandler CanGoBackChanged;

		// Token: 0x140003BA RID: 954
		// (add) Token: 0x060049B1 RID: 18865 RVA: 0x00133280 File Offset: 0x00131480
		// (remove) Token: 0x060049B2 RID: 18866 RVA: 0x001332B8 File Offset: 0x001314B8
		[Browsable(false)]
		[SRCategory("CatPropertyChanged")]
		[SRDescription("WebBrowserCanGoForwardChangedDescr")]
		public event EventHandler CanGoForwardChanged;

		// Token: 0x140003BB RID: 955
		// (add) Token: 0x060049B3 RID: 18867 RVA: 0x001332F0 File Offset: 0x001314F0
		// (remove) Token: 0x060049B4 RID: 18868 RVA: 0x00133328 File Offset: 0x00131528
		[SRCategory("CatBehavior")]
		[SRDescription("WebBrowserDocumentCompletedDescr")]
		public event WebBrowserDocumentCompletedEventHandler DocumentCompleted;

		// Token: 0x140003BC RID: 956
		// (add) Token: 0x060049B5 RID: 18869 RVA: 0x00133360 File Offset: 0x00131560
		// (remove) Token: 0x060049B6 RID: 18870 RVA: 0x00133398 File Offset: 0x00131598
		[Browsable(false)]
		[SRCategory("CatPropertyChanged")]
		[SRDescription("WebBrowserDocumentTitleChangedDescr")]
		public event EventHandler DocumentTitleChanged;

		// Token: 0x140003BD RID: 957
		// (add) Token: 0x060049B7 RID: 18871 RVA: 0x001333D0 File Offset: 0x001315D0
		// (remove) Token: 0x060049B8 RID: 18872 RVA: 0x00133408 File Offset: 0x00131608
		[Browsable(false)]
		[SRCategory("CatPropertyChanged")]
		[SRDescription("WebBrowserEncryptionLevelChangedDescr")]
		public event EventHandler EncryptionLevelChanged;

		// Token: 0x140003BE RID: 958
		// (add) Token: 0x060049B9 RID: 18873 RVA: 0x00133440 File Offset: 0x00131640
		// (remove) Token: 0x060049BA RID: 18874 RVA: 0x00133478 File Offset: 0x00131678
		[SRCategory("CatBehavior")]
		[SRDescription("WebBrowserFileDownloadDescr")]
		public event EventHandler FileDownload;

		// Token: 0x140003BF RID: 959
		// (add) Token: 0x060049BB RID: 18875 RVA: 0x001334B0 File Offset: 0x001316B0
		// (remove) Token: 0x060049BC RID: 18876 RVA: 0x001334E8 File Offset: 0x001316E8
		[SRCategory("CatAction")]
		[SRDescription("WebBrowserNavigatedDescr")]
		public event WebBrowserNavigatedEventHandler Navigated;

		// Token: 0x140003C0 RID: 960
		// (add) Token: 0x060049BD RID: 18877 RVA: 0x00133520 File Offset: 0x00131720
		// (remove) Token: 0x060049BE RID: 18878 RVA: 0x00133558 File Offset: 0x00131758
		[SRCategory("CatAction")]
		[SRDescription("WebBrowserNavigatingDescr")]
		public event WebBrowserNavigatingEventHandler Navigating;

		// Token: 0x140003C1 RID: 961
		// (add) Token: 0x060049BF RID: 18879 RVA: 0x00133590 File Offset: 0x00131790
		// (remove) Token: 0x060049C0 RID: 18880 RVA: 0x001335C8 File Offset: 0x001317C8
		[SRCategory("CatAction")]
		[SRDescription("WebBrowserNewWindowDescr")]
		public event CancelEventHandler NewWindow;

		// Token: 0x140003C2 RID: 962
		// (add) Token: 0x060049C1 RID: 18881 RVA: 0x00133600 File Offset: 0x00131800
		// (remove) Token: 0x060049C2 RID: 18882 RVA: 0x00133638 File Offset: 0x00131838
		[SRCategory("CatAction")]
		[SRDescription("WebBrowserProgressChangedDescr")]
		public event WebBrowserProgressChangedEventHandler ProgressChanged;

		// Token: 0x140003C3 RID: 963
		// (add) Token: 0x060049C3 RID: 18883 RVA: 0x00133670 File Offset: 0x00131870
		// (remove) Token: 0x060049C4 RID: 18884 RVA: 0x001336A8 File Offset: 0x001318A8
		[Browsable(false)]
		[SRCategory("CatPropertyChanged")]
		[SRDescription("WebBrowserStatusTextChangedDescr")]
		public event EventHandler StatusTextChanged;

		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x060049C5 RID: 18885 RVA: 0x001336E0 File Offset: 0x001318E0
		public override bool Focused
		{
			get
			{
				if (base.Focused)
				{
					return true;
				}
				IntPtr focus = UnsafeNativeMethods.GetFocus();
				return focus != IntPtr.Zero && SafeNativeMethods.IsChild(new HandleRef(this, base.Handle), new HandleRef(null, focus));
			}
		}

		// Token: 0x060049C6 RID: 18886 RVA: 0x00133724 File Offset: 0x00131924
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.htmlShimManager != null)
				{
					this.htmlShimManager.Dispose();
				}
				this.DetachSink();
				base.ActiveXSite.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x060049C7 RID: 18887 RVA: 0x00133754 File Offset: 0x00131954
		protected override Size DefaultSize
		{
			get
			{
				return new Size(250, 250);
			}
		}

		// Token: 0x060049C8 RID: 18888 RVA: 0x00133765 File Offset: 0x00131965
		protected override void AttachInterfaces(object nativeActiveXObject)
		{
			this.axIWebBrowser2 = (UnsafeNativeMethods.IWebBrowser2)nativeActiveXObject;
		}

		// Token: 0x060049C9 RID: 18889 RVA: 0x00133773 File Offset: 0x00131973
		protected override void DetachInterfaces()
		{
			this.axIWebBrowser2 = null;
		}

		// Token: 0x060049CA RID: 18890 RVA: 0x0013377C File Offset: 0x0013197C
		protected override WebBrowserSiteBase CreateWebBrowserSiteBase()
		{
			return new WebBrowser.WebBrowserSite(this);
		}

		// Token: 0x060049CB RID: 18891 RVA: 0x00133784 File Offset: 0x00131984
		protected override void CreateSink()
		{
			object activeXInstance = this.activeXInstance;
			if (activeXInstance != null)
			{
				this.webBrowserEvent = new WebBrowser.WebBrowserEvent(this);
				this.webBrowserEvent.AllowNavigation = this.AllowNavigation;
				this.cookie = new AxHost.ConnectionPointCookie(activeXInstance, this.webBrowserEvent, typeof(UnsafeNativeMethods.DWebBrowserEvents2));
			}
		}

		// Token: 0x060049CC RID: 18892 RVA: 0x001337D4 File Offset: 0x001319D4
		protected override void DetachSink()
		{
			if (this.cookie != null)
			{
				this.cookie.Disconnect();
				this.cookie = null;
			}
		}

		// Token: 0x060049CD RID: 18893 RVA: 0x001337F0 File Offset: 0x001319F0
		internal override void OnTopMostActiveXParentChanged(EventArgs e)
		{
			if (base.TopMostParent.IsIEParent)
			{
				WebBrowser.createdInIE = true;
				this.CheckIfCreatedInIE();
				return;
			}
			WebBrowser.createdInIE = false;
			base.OnTopMostActiveXParentChanged(e);
		}

		// Token: 0x060049CE RID: 18894 RVA: 0x00133819 File Offset: 0x00131A19
		protected virtual void OnCanGoBackChanged(EventArgs e)
		{
			if (this.CanGoBackChanged != null)
			{
				this.CanGoBackChanged(this, e);
			}
		}

		// Token: 0x060049CF RID: 18895 RVA: 0x00133830 File Offset: 0x00131A30
		protected virtual void OnCanGoForwardChanged(EventArgs e)
		{
			if (this.CanGoForwardChanged != null)
			{
				this.CanGoForwardChanged(this, e);
			}
		}

		// Token: 0x060049D0 RID: 18896 RVA: 0x00133847 File Offset: 0x00131A47
		protected virtual void OnDocumentCompleted(WebBrowserDocumentCompletedEventArgs e)
		{
			this.AxIWebBrowser2.RegisterAsDropTarget = this.AllowWebBrowserDrop;
			if (this.DocumentCompleted != null)
			{
				this.DocumentCompleted(this, e);
			}
		}

		// Token: 0x060049D1 RID: 18897 RVA: 0x0013386F File Offset: 0x00131A6F
		protected virtual void OnDocumentTitleChanged(EventArgs e)
		{
			if (this.DocumentTitleChanged != null)
			{
				this.DocumentTitleChanged(this, e);
			}
		}

		// Token: 0x060049D2 RID: 18898 RVA: 0x00133886 File Offset: 0x00131A86
		protected virtual void OnEncryptionLevelChanged(EventArgs e)
		{
			if (this.EncryptionLevelChanged != null)
			{
				this.EncryptionLevelChanged(this, e);
			}
		}

		// Token: 0x060049D3 RID: 18899 RVA: 0x0013389D File Offset: 0x00131A9D
		protected virtual void OnFileDownload(EventArgs e)
		{
			if (this.FileDownload != null)
			{
				this.FileDownload(this, e);
			}
		}

		// Token: 0x060049D4 RID: 18900 RVA: 0x001338B4 File Offset: 0x00131AB4
		protected virtual void OnNavigated(WebBrowserNavigatedEventArgs e)
		{
			if (this.Navigated != null)
			{
				this.Navigated(this, e);
			}
		}

		// Token: 0x060049D5 RID: 18901 RVA: 0x001338CB File Offset: 0x00131ACB
		protected virtual void OnNavigating(WebBrowserNavigatingEventArgs e)
		{
			if (this.Navigating != null)
			{
				this.Navigating(this, e);
			}
		}

		// Token: 0x060049D6 RID: 18902 RVA: 0x001338E2 File Offset: 0x00131AE2
		protected virtual void OnNewWindow(CancelEventArgs e)
		{
			if (this.NewWindow != null)
			{
				this.NewWindow(this, e);
			}
		}

		// Token: 0x060049D7 RID: 18903 RVA: 0x001338F9 File Offset: 0x00131AF9
		protected virtual void OnProgressChanged(WebBrowserProgressChangedEventArgs e)
		{
			if (this.ProgressChanged != null)
			{
				this.ProgressChanged(this, e);
			}
		}

		// Token: 0x060049D8 RID: 18904 RVA: 0x00133910 File Offset: 0x00131B10
		protected virtual void OnStatusTextChanged(EventArgs e)
		{
			if (this.StatusTextChanged != null)
			{
				this.StatusTextChanged(this, e);
			}
		}

		// Token: 0x1700122A RID: 4650
		// (get) Token: 0x060049D9 RID: 18905 RVA: 0x00133927 File Offset: 0x00131B27
		internal HtmlShimManager ShimManager
		{
			get
			{
				if (this.htmlShimManager == null)
				{
					this.htmlShimManager = new HtmlShimManager();
				}
				return this.htmlShimManager;
			}
		}

		// Token: 0x060049DA RID: 18906 RVA: 0x00133942 File Offset: 0x00131B42
		private void CheckIfCreatedInIE()
		{
			if (!WebBrowser.createdInIE)
			{
				return;
			}
			if (this.ParentInternal != null)
			{
				this.ParentInternal.Controls.Remove(this);
				base.Dispose();
				return;
			}
			base.Dispose();
			throw new NotSupportedException(SR.GetString("WebBrowserInIENotSupported"));
		}

		// Token: 0x060049DB RID: 18907 RVA: 0x00133984 File Offset: 0x00131B84
		internal static void EnsureUrlConnectPermission(Uri url)
		{
			WebPermission webPermission = new WebPermission(NetworkAccess.Connect, url.AbsoluteUri);
			webPermission.Demand();
		}

		// Token: 0x060049DC RID: 18908 RVA: 0x001339A5 File Offset: 0x00131BA5
		private string ReadyNavigateToUrl(string urlString)
		{
			if (string.IsNullOrEmpty(urlString))
			{
				urlString = "about:blank";
			}
			if (!this.webBrowserState[2])
			{
				this.documentStreamToSetOnLoad = null;
			}
			return urlString;
		}

		// Token: 0x060049DD RID: 18909 RVA: 0x001339CC File Offset: 0x00131BCC
		private string ReadyNavigateToUrl(Uri url)
		{
			string urlString;
			if (url == null)
			{
				urlString = "about:blank";
			}
			else
			{
				if (!url.IsAbsoluteUri)
				{
					throw new ArgumentException(SR.GetString("WebBrowserNavigateAbsoluteUri", new object[]
					{
						"uri"
					}));
				}
				urlString = (url.IsFile ? url.OriginalString : url.AbsoluteUri);
			}
			return this.ReadyNavigateToUrl(urlString);
		}

		// Token: 0x060049DE RID: 18910 RVA: 0x00133A30 File Offset: 0x00131C30
		private void PerformNavigateHelper(string urlString, bool newWindow, string targetFrameName, byte[] postData, string headers)
		{
			object obj = urlString;
			object obj2 = newWindow ? 1 : 0;
			object obj3 = targetFrameName;
			object obj4 = postData;
			object obj5 = headers;
			this.PerformNavigate2(ref obj, ref obj2, ref obj3, ref obj4, ref obj5);
		}

		// Token: 0x060049DF RID: 18911 RVA: 0x00133A68 File Offset: 0x00131C68
		private void PerformNavigate2(ref object URL, ref object flags, ref object targetFrameName, ref object postData, ref object headers)
		{
			try
			{
				this.AxIWebBrowser2.Navigate2(ref URL, ref flags, ref targetFrameName, ref postData, ref headers);
			}
			catch (COMException ex)
			{
				if (ex.ErrorCode != -2147023673)
				{
					throw;
				}
			}
		}

		// Token: 0x060049E0 RID: 18912 RVA: 0x00133AAC File Offset: 0x00131CAC
		private bool ShouldSerializeDocumentText()
		{
			return this.IsValidUrl;
		}

		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x060049E1 RID: 18913 RVA: 0x00133AB4 File Offset: 0x00131CB4
		private bool IsValidUrl
		{
			get
			{
				return this.Url == null || this.Url.AbsoluteUri == "about:blank";
			}
		}

		// Token: 0x060049E2 RID: 18914 RVA: 0x00133ADB File Offset: 0x00131CDB
		private bool ShouldSerializeUrl()
		{
			return !this.ShouldSerializeDocumentText();
		}

		// Token: 0x060049E3 RID: 18915 RVA: 0x00133AE8 File Offset: 0x00131CE8
		private bool ShowContextMenu(int x, int y)
		{
			ContextMenuStrip contextMenuStrip = this.ContextMenuStrip;
			ContextMenu contextMenu = (contextMenuStrip != null) ? null : this.ContextMenu;
			if (contextMenuStrip == null && contextMenu == null)
			{
				return false;
			}
			bool isKeyboardActivated = false;
			Point point;
			if (x == -1)
			{
				isKeyboardActivated = true;
				point = new Point(base.Width / 2, base.Height / 2);
			}
			else
			{
				point = base.PointToClientInternal(new Point(x, y));
			}
			if (base.ClientRectangle.Contains(point))
			{
				if (contextMenuStrip != null)
				{
					contextMenuStrip.ShowInternal(this, point, isKeyboardActivated);
				}
				else if (contextMenu != null)
				{
					contextMenu.Show(this, point);
				}
				return true;
			}
			return false;
		}

		// Token: 0x060049E4 RID: 18916 RVA: 0x00133B70 File Offset: 0x00131D70
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg == 123)
			{
				int x = NativeMethods.Util.SignedLOWORD(m.LParam);
				int y = NativeMethods.Util.SignedHIWORD(m.LParam);
				if (!this.ShowContextMenu(x, y))
				{
					this.DefWndProc(ref m);
					return;
				}
			}
			else
			{
				base.WndProc(ref m);
			}
		}

		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x060049E5 RID: 18917 RVA: 0x00133BBC File Offset: 0x00131DBC
		private UnsafeNativeMethods.IWebBrowser2 AxIWebBrowser2
		{
			get
			{
				if (this.axIWebBrowser2 == null)
				{
					if (base.IsDisposed)
					{
						throw new ObjectDisposedException(base.GetType().Name);
					}
					base.TransitionUpTo(WebBrowserHelper.AXState.InPlaceActive);
				}
				if (this.axIWebBrowser2 == null)
				{
					throw new InvalidOperationException(SR.GetString("WebBrowserNoCastToIWebBrowser2"));
				}
				return this.axIWebBrowser2;
			}
		}

		// Token: 0x040026F1 RID: 9969
		private static bool createdInIE;

		// Token: 0x040026F2 RID: 9970
		private UnsafeNativeMethods.IWebBrowser2 axIWebBrowser2;

		// Token: 0x040026F3 RID: 9971
		private AxHost.ConnectionPointCookie cookie;

		// Token: 0x040026F4 RID: 9972
		private Stream documentStreamToSetOnLoad;

		// Token: 0x040026F5 RID: 9973
		private WebBrowserEncryptionLevel encryptionLevel;

		// Token: 0x040026F6 RID: 9974
		private object objectForScripting;

		// Token: 0x040026F7 RID: 9975
		private WebBrowser.WebBrowserEvent webBrowserEvent;

		// Token: 0x040026F8 RID: 9976
		internal string statusText = "";

		// Token: 0x040026F9 RID: 9977
		private const int WEBBROWSERSTATE_webBrowserShortcutsEnabled = 1;

		// Token: 0x040026FA RID: 9978
		private const int WEBBROWSERSTATE_documentStreamJustSet = 2;

		// Token: 0x040026FB RID: 9979
		private const int WEBBROWSERSTATE_isWebBrowserContextMenuEnabled = 4;

		// Token: 0x040026FC RID: 9980
		private const int WEBBROWSERSTATE_canGoBack = 8;

		// Token: 0x040026FD RID: 9981
		private const int WEBBROWSERSTATE_canGoForward = 16;

		// Token: 0x040026FE RID: 9982
		private const int WEBBROWSERSTATE_scrollbarsEnabled = 32;

		// Token: 0x040026FF RID: 9983
		private const int WEBBROWSERSTATE_allowNavigation = 64;

		// Token: 0x04002700 RID: 9984
		private BitVector32 webBrowserState;

		// Token: 0x0400270C RID: 9996
		private HtmlShimManager htmlShimManager;

		// Token: 0x020007FC RID: 2044
		[ComVisible(false)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected class WebBrowserSite : WebBrowserSiteBase, UnsafeNativeMethods.IDocHostUIHandler
		{
			// Token: 0x06006E14 RID: 28180 RVA: 0x00193B8B File Offset: 0x00191D8B
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public WebBrowserSite(WebBrowser host) : base(host)
			{
			}

			// Token: 0x06006E15 RID: 28181 RVA: 0x00193B94 File Offset: 0x00191D94
			int UnsafeNativeMethods.IDocHostUIHandler.ShowContextMenu(int dwID, NativeMethods.POINT pt, object pcmdtReserved, object pdispReserved)
			{
				WebBrowser webBrowser = (WebBrowser)base.Host;
				if (webBrowser.IsWebBrowserContextMenuEnabled)
				{
					return 1;
				}
				if (pt.x == 0 && pt.y == 0)
				{
					pt.x = -1;
					pt.y = -1;
				}
				webBrowser.ShowContextMenu(pt.x, pt.y);
				return 0;
			}

			// Token: 0x06006E16 RID: 28182 RVA: 0x00193BEC File Offset: 0x00191DEC
			int UnsafeNativeMethods.IDocHostUIHandler.GetHostInfo(NativeMethods.DOCHOSTUIINFO info)
			{
				WebBrowser webBrowser = (WebBrowser)base.Host;
				info.dwDoubleClick = 0;
				info.dwFlags = 2097168;
				if (webBrowser.ScrollBarsEnabled)
				{
					info.dwFlags |= 128;
				}
				else
				{
					info.dwFlags |= 8;
				}
				if (Application.RenderWithVisualStyles)
				{
					info.dwFlags |= 262144;
				}
				else
				{
					info.dwFlags |= 524288;
				}
				return 0;
			}

			// Token: 0x06006E17 RID: 28183 RVA: 0x00033D5C File Offset: 0x00031F5C
			int UnsafeNativeMethods.IDocHostUIHandler.EnableModeless(bool fEnable)
			{
				return -2147467263;
			}

			// Token: 0x06006E18 RID: 28184 RVA: 0x0000E244 File Offset: 0x0000C444
			int UnsafeNativeMethods.IDocHostUIHandler.ShowUI(int dwID, UnsafeNativeMethods.IOleInPlaceActiveObject activeObject, NativeMethods.IOleCommandTarget commandTarget, UnsafeNativeMethods.IOleInPlaceFrame frame, UnsafeNativeMethods.IOleInPlaceUIWindow doc)
			{
				return 1;
			}

			// Token: 0x06006E19 RID: 28185 RVA: 0x00033D5C File Offset: 0x00031F5C
			int UnsafeNativeMethods.IDocHostUIHandler.HideUI()
			{
				return -2147467263;
			}

			// Token: 0x06006E1A RID: 28186 RVA: 0x00033D5C File Offset: 0x00031F5C
			int UnsafeNativeMethods.IDocHostUIHandler.UpdateUI()
			{
				return -2147467263;
			}

			// Token: 0x06006E1B RID: 28187 RVA: 0x00033D5C File Offset: 0x00031F5C
			int UnsafeNativeMethods.IDocHostUIHandler.OnDocWindowActivate(bool fActivate)
			{
				return -2147467263;
			}

			// Token: 0x06006E1C RID: 28188 RVA: 0x00033D5C File Offset: 0x00031F5C
			int UnsafeNativeMethods.IDocHostUIHandler.OnFrameWindowActivate(bool fActivate)
			{
				return -2147467263;
			}

			// Token: 0x06006E1D RID: 28189 RVA: 0x00033D5C File Offset: 0x00031F5C
			int UnsafeNativeMethods.IDocHostUIHandler.ResizeBorder(NativeMethods.COMRECT rect, UnsafeNativeMethods.IOleInPlaceUIWindow doc, bool fFrameWindow)
			{
				return -2147467263;
			}

			// Token: 0x06006E1E RID: 28190 RVA: 0x00033D5C File Offset: 0x00031F5C
			int UnsafeNativeMethods.IDocHostUIHandler.GetOptionKeyPath(string[] pbstrKey, int dw)
			{
				return -2147467263;
			}

			// Token: 0x06006E1F RID: 28191 RVA: 0x0000E2D3 File Offset: 0x0000C4D3
			int UnsafeNativeMethods.IDocHostUIHandler.GetDropTarget(UnsafeNativeMethods.IOleDropTarget pDropTarget, out UnsafeNativeMethods.IOleDropTarget ppDropTarget)
			{
				ppDropTarget = null;
				return -2147467263;
			}

			// Token: 0x06006E20 RID: 28192 RVA: 0x00193C70 File Offset: 0x00191E70
			int UnsafeNativeMethods.IDocHostUIHandler.GetExternal(out object ppDispatch)
			{
				WebBrowser webBrowser = (WebBrowser)base.Host;
				ppDispatch = webBrowser.ObjectForScripting;
				return 0;
			}

			// Token: 0x06006E21 RID: 28193 RVA: 0x00193C94 File Offset: 0x00191E94
			int UnsafeNativeMethods.IDocHostUIHandler.TranslateAccelerator(ref NativeMethods.MSG msg, ref Guid group, int nCmdID)
			{
				WebBrowser webBrowser = (WebBrowser)base.Host;
				if (webBrowser.WebBrowserShortcutsEnabled)
				{
					return 1;
				}
				int num = (int)msg.wParam | (int)Control.ModifierKeys;
				if (msg.message != 258 && Enum.IsDefined(typeof(Shortcut), (Shortcut)num))
				{
					return 0;
				}
				return 1;
			}

			// Token: 0x06006E22 RID: 28194 RVA: 0x00193CF0 File Offset: 0x00191EF0
			int UnsafeNativeMethods.IDocHostUIHandler.TranslateUrl(int dwTranslate, string strUrlIn, out string pstrUrlOut)
			{
				pstrUrlOut = null;
				return 1;
			}

			// Token: 0x06006E23 RID: 28195 RVA: 0x00193CF6 File Offset: 0x00191EF6
			int UnsafeNativeMethods.IDocHostUIHandler.FilterDataObject(IDataObject pDO, out IDataObject ppDORet)
			{
				ppDORet = null;
				return 1;
			}

			// Token: 0x06006E24 RID: 28196 RVA: 0x00193CFC File Offset: 0x00191EFC
			internal override void OnPropertyChanged(int dispid)
			{
				if (dispid != -525)
				{
					base.OnPropertyChanged(dispid);
				}
			}
		}

		// Token: 0x020007FD RID: 2045
		[ClassInterface(ClassInterfaceType.None)]
		private class WebBrowserEvent : StandardOleMarshalObject, UnsafeNativeMethods.DWebBrowserEvents2
		{
			// Token: 0x06006E25 RID: 28197 RVA: 0x00193D0D File Offset: 0x00191F0D
			public WebBrowserEvent(WebBrowser parent)
			{
				this.parent = parent;
			}

			// Token: 0x170017D6 RID: 6102
			// (get) Token: 0x06006E26 RID: 28198 RVA: 0x00193D1C File Offset: 0x00191F1C
			// (set) Token: 0x06006E27 RID: 28199 RVA: 0x00193D24 File Offset: 0x00191F24
			public bool AllowNavigation
			{
				get
				{
					return this.allowNavigation;
				}
				set
				{
					this.allowNavigation = value;
				}
			}

			// Token: 0x06006E28 RID: 28200 RVA: 0x00193D2D File Offset: 0x00191F2D
			public void CommandStateChange(long command, bool enable)
			{
				if (command == 2L)
				{
					this.parent.CanGoBackInternal = enable;
					return;
				}
				if (command == 1L)
				{
					this.parent.CanGoForwardInternal = enable;
				}
			}

			// Token: 0x06006E29 RID: 28201 RVA: 0x00193D54 File Offset: 0x00191F54
			public void BeforeNavigate2(object pDisp, ref object urlObject, ref object flags, ref object targetFrameName, ref object postData, ref object headers, ref bool cancel)
			{
				if (this.AllowNavigation || !this.haveNavigated)
				{
					if (targetFrameName == null)
					{
						targetFrameName = "";
					}
					if (headers == null)
					{
						headers = "";
					}
					string uriString = (urlObject == null) ? "" : ((string)urlObject);
					WebBrowserNavigatingEventArgs webBrowserNavigatingEventArgs = new WebBrowserNavigatingEventArgs(new Uri(uriString), (targetFrameName == null) ? "" : ((string)targetFrameName));
					this.parent.OnNavigating(webBrowserNavigatingEventArgs);
					cancel = webBrowserNavigatingEventArgs.Cancel;
					return;
				}
				cancel = true;
			}

			// Token: 0x06006E2A RID: 28202 RVA: 0x00193DD8 File Offset: 0x00191FD8
			public void DocumentComplete(object pDisp, ref object urlObject)
			{
				this.haveNavigated = true;
				if (this.parent.documentStreamToSetOnLoad != null && (string)urlObject == "about:blank")
				{
					HtmlDocument document = this.parent.Document;
					if (document != null)
					{
						UnsafeNativeMethods.IPersistStreamInit persistStreamInit = document.DomDocument as UnsafeNativeMethods.IPersistStreamInit;
						UnsafeNativeMethods.IStream pstm = new UnsafeNativeMethods.ComStreamFromDataStream(this.parent.documentStreamToSetOnLoad);
						persistStreamInit.Load(pstm);
						document.Encoding = "unicode";
					}
					this.parent.documentStreamToSetOnLoad = null;
					return;
				}
				string uriString = (urlObject == null) ? "" : urlObject.ToString();
				WebBrowserDocumentCompletedEventArgs e = new WebBrowserDocumentCompletedEventArgs(new Uri(uriString));
				this.parent.OnDocumentCompleted(e);
			}

			// Token: 0x06006E2B RID: 28203 RVA: 0x00193E8A File Offset: 0x0019208A
			public void TitleChange(string text)
			{
				this.parent.OnDocumentTitleChanged(EventArgs.Empty);
			}

			// Token: 0x06006E2C RID: 28204 RVA: 0x00193E9C File Offset: 0x0019209C
			public void SetSecureLockIcon(int secureLockIcon)
			{
				this.parent.encryptionLevel = (WebBrowserEncryptionLevel)secureLockIcon;
				this.parent.OnEncryptionLevelChanged(EventArgs.Empty);
			}

			// Token: 0x06006E2D RID: 28205 RVA: 0x00193EBC File Offset: 0x001920BC
			public void NavigateComplete2(object pDisp, ref object urlObject)
			{
				string uriString = (urlObject == null) ? "" : ((string)urlObject);
				WebBrowserNavigatedEventArgs e = new WebBrowserNavigatedEventArgs(new Uri(uriString));
				this.parent.OnNavigated(e);
			}

			// Token: 0x06006E2E RID: 28206 RVA: 0x00193EF4 File Offset: 0x001920F4
			public void NewWindow2(ref object ppDisp, ref bool cancel)
			{
				CancelEventArgs cancelEventArgs = new CancelEventArgs();
				this.parent.OnNewWindow(cancelEventArgs);
				cancel = cancelEventArgs.Cancel;
			}

			// Token: 0x06006E2F RID: 28207 RVA: 0x00193F1C File Offset: 0x0019211C
			public void ProgressChange(int progress, int progressMax)
			{
				WebBrowserProgressChangedEventArgs e = new WebBrowserProgressChangedEventArgs((long)progress, (long)progressMax);
				this.parent.OnProgressChanged(e);
			}

			// Token: 0x06006E30 RID: 28208 RVA: 0x00193F3F File Offset: 0x0019213F
			public void StatusTextChange(string text)
			{
				this.parent.statusText = ((text == null) ? "" : text);
				this.parent.OnStatusTextChanged(EventArgs.Empty);
			}

			// Token: 0x06006E31 RID: 28209 RVA: 0x00193F67 File Offset: 0x00192167
			public void DownloadBegin()
			{
				this.parent.OnFileDownload(EventArgs.Empty);
			}

			// Token: 0x06006E32 RID: 28210 RVA: 0x0000704A File Offset: 0x0000524A
			public void FileDownload(ref bool cancel)
			{
			}

			// Token: 0x06006E33 RID: 28211 RVA: 0x0000704A File Offset: 0x0000524A
			public void PrivacyImpactedStateChange(bool bImpacted)
			{
			}

			// Token: 0x06006E34 RID: 28212 RVA: 0x0000704A File Offset: 0x0000524A
			public void UpdatePageStatus(object pDisp, ref object nPage, ref object fDone)
			{
			}

			// Token: 0x06006E35 RID: 28213 RVA: 0x0000704A File Offset: 0x0000524A
			public void PrintTemplateTeardown(object pDisp)
			{
			}

			// Token: 0x06006E36 RID: 28214 RVA: 0x0000704A File Offset: 0x0000524A
			public void PrintTemplateInstantiation(object pDisp)
			{
			}

			// Token: 0x06006E37 RID: 28215 RVA: 0x0000704A File Offset: 0x0000524A
			public void NavigateError(object pDisp, ref object url, ref object frame, ref object statusCode, ref bool cancel)
			{
			}

			// Token: 0x06006E38 RID: 28216 RVA: 0x0000704A File Offset: 0x0000524A
			public void ClientToHostWindow(ref long cX, ref long cY)
			{
			}

			// Token: 0x06006E39 RID: 28217 RVA: 0x0000704A File Offset: 0x0000524A
			public void WindowClosing(bool isChildWindow, ref bool cancel)
			{
			}

			// Token: 0x06006E3A RID: 28218 RVA: 0x0000704A File Offset: 0x0000524A
			public void WindowSetHeight(int height)
			{
			}

			// Token: 0x06006E3B RID: 28219 RVA: 0x0000704A File Offset: 0x0000524A
			public void WindowSetWidth(int width)
			{
			}

			// Token: 0x06006E3C RID: 28220 RVA: 0x0000704A File Offset: 0x0000524A
			public void WindowSetTop(int top)
			{
			}

			// Token: 0x06006E3D RID: 28221 RVA: 0x0000704A File Offset: 0x0000524A
			public void WindowSetLeft(int left)
			{
			}

			// Token: 0x06006E3E RID: 28222 RVA: 0x0000704A File Offset: 0x0000524A
			public void WindowSetResizable(bool resizable)
			{
			}

			// Token: 0x06006E3F RID: 28223 RVA: 0x0000704A File Offset: 0x0000524A
			public void OnTheaterMode(bool theaterMode)
			{
			}

			// Token: 0x06006E40 RID: 28224 RVA: 0x0000704A File Offset: 0x0000524A
			public void OnFullScreen(bool fullScreen)
			{
			}

			// Token: 0x06006E41 RID: 28225 RVA: 0x0000704A File Offset: 0x0000524A
			public void OnStatusBar(bool statusBar)
			{
			}

			// Token: 0x06006E42 RID: 28226 RVA: 0x0000704A File Offset: 0x0000524A
			public void OnMenuBar(bool menuBar)
			{
			}

			// Token: 0x06006E43 RID: 28227 RVA: 0x0000704A File Offset: 0x0000524A
			public void OnToolBar(bool toolBar)
			{
			}

			// Token: 0x06006E44 RID: 28228 RVA: 0x0000704A File Offset: 0x0000524A
			public void OnVisible(bool visible)
			{
			}

			// Token: 0x06006E45 RID: 28229 RVA: 0x0000704A File Offset: 0x0000524A
			public void OnQuit()
			{
			}

			// Token: 0x06006E46 RID: 28230 RVA: 0x0000704A File Offset: 0x0000524A
			public void PropertyChange(string szProperty)
			{
			}

			// Token: 0x06006E47 RID: 28231 RVA: 0x0000704A File Offset: 0x0000524A
			public void DownloadComplete()
			{
			}

			// Token: 0x04004229 RID: 16937
			private WebBrowser parent;

			// Token: 0x0400422A RID: 16938
			private bool allowNavigation;

			// Token: 0x0400422B RID: 16939
			private bool haveNavigated;
		}
	}
}
