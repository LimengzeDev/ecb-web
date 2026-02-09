using System;
using System.ComponentModel;

namespace System.Web.UI
{
	// Token: 0x020002F0 RID: 752
	public sealed class PostBackOptions
	{
		// Token: 0x060022DF RID: 8927 RVA: 0x00071B90 File Offset: 0x0006FD90
		public PostBackOptions(Control targetControl) : this(targetControl, null, null, false, false, false, true, false, null)
		{
		}

		// Token: 0x060022E0 RID: 8928 RVA: 0x00071BAC File Offset: 0x0006FDAC
		public PostBackOptions(Control targetControl, string argument) : this(targetControl, argument, null, false, false, false, true, false, null)
		{
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x00071BC8 File Offset: 0x0006FDC8
		public PostBackOptions(Control targetControl, string argument, string actionUrl, bool autoPostBack, bool requiresJavaScriptProtocol, bool trackFocus, bool clientSubmit, bool performValidation, string validationGroup)
		{
			if (targetControl == null)
			{
				throw new ArgumentNullException("targetControl");
			}
			this._actionUrl = actionUrl;
			this._argument = argument;
			this._autoPostBack = autoPostBack;
			this._clientSubmit = clientSubmit;
			this._requiresJavaScriptProtocol = requiresJavaScriptProtocol;
			this._performValidation = performValidation;
			this._trackFocus = trackFocus;
			this._targetControl = targetControl;
			this._validationGroup = validationGroup;
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x060022E2 RID: 8930 RVA: 0x00071C35 File Offset: 0x0006FE35
		// (set) Token: 0x060022E3 RID: 8931 RVA: 0x00071C3D File Offset: 0x0006FE3D
		[DefaultValue("")]
		public string ActionUrl
		{
			get
			{
				return this._actionUrl;
			}
			set
			{
				this._actionUrl = value;
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x060022E4 RID: 8932 RVA: 0x00071C46 File Offset: 0x0006FE46
		// (set) Token: 0x060022E5 RID: 8933 RVA: 0x00071C4E File Offset: 0x0006FE4E
		[DefaultValue("")]
		public string Argument
		{
			get
			{
				return this._argument;
			}
			set
			{
				this._argument = value;
			}
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x060022E6 RID: 8934 RVA: 0x00071C57 File Offset: 0x0006FE57
		// (set) Token: 0x060022E7 RID: 8935 RVA: 0x00071C5F File Offset: 0x0006FE5F
		[DefaultValue(false)]
		public bool AutoPostBack
		{
			get
			{
				return this._autoPostBack;
			}
			set
			{
				this._autoPostBack = value;
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x060022E8 RID: 8936 RVA: 0x00071C68 File Offset: 0x0006FE68
		// (set) Token: 0x060022E9 RID: 8937 RVA: 0x00071C70 File Offset: 0x0006FE70
		[DefaultValue(true)]
		public bool ClientSubmit
		{
			get
			{
				return this._clientSubmit;
			}
			set
			{
				this._clientSubmit = value;
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x060022EA RID: 8938 RVA: 0x00071C79 File Offset: 0x0006FE79
		// (set) Token: 0x060022EB RID: 8939 RVA: 0x00071C81 File Offset: 0x0006FE81
		[DefaultValue(true)]
		public bool RequiresJavaScriptProtocol
		{
			get
			{
				return this._requiresJavaScriptProtocol;
			}
			set
			{
				this._requiresJavaScriptProtocol = value;
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x060022EC RID: 8940 RVA: 0x00071C8A File Offset: 0x0006FE8A
		// (set) Token: 0x060022ED RID: 8941 RVA: 0x00071C92 File Offset: 0x0006FE92
		[DefaultValue(false)]
		public bool PerformValidation
		{
			get
			{
				return this._performValidation;
			}
			set
			{
				this._performValidation = value;
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x060022EE RID: 8942 RVA: 0x00071C9B File Offset: 0x0006FE9B
		// (set) Token: 0x060022EF RID: 8943 RVA: 0x00071CA3 File Offset: 0x0006FEA3
		[DefaultValue("")]
		public string ValidationGroup
		{
			get
			{
				return this._validationGroup;
			}
			set
			{
				this._validationGroup = value;
			}
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x060022F0 RID: 8944 RVA: 0x00071CAC File Offset: 0x0006FEAC
		[DefaultValue(null)]
		public Control TargetControl
		{
			get
			{
				return this._targetControl;
			}
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x060022F1 RID: 8945 RVA: 0x00071CB4 File Offset: 0x0006FEB4
		// (set) Token: 0x060022F2 RID: 8946 RVA: 0x00071CBC File Offset: 0x0006FEBC
		[DefaultValue(false)]
		public bool TrackFocus
		{
			get
			{
				return this._trackFocus;
			}
			set
			{
				this._trackFocus = value;
			}
		}

		// Token: 0x04001C84 RID: 7300
		private string _actionUrl;

		// Token: 0x04001C85 RID: 7301
		private string _argument;

		// Token: 0x04001C86 RID: 7302
		private string _validationGroup;

		// Token: 0x04001C87 RID: 7303
		private bool _autoPostBack;

		// Token: 0x04001C88 RID: 7304
		private bool _requiresJavaScriptProtocol;

		// Token: 0x04001C89 RID: 7305
		private bool _performValidation;

		// Token: 0x04001C8A RID: 7306
		private bool _trackFocus;

		// Token: 0x04001C8B RID: 7307
		private bool _clientSubmit = true;

		// Token: 0x04001C8C RID: 7308
		private Control _targetControl;
	}
}
