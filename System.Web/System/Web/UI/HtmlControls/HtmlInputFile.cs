using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200034E RID: 846
	[ValidationProperty("Value")]
	public class HtmlInputFile : HtmlInputControl, IPostBackDataHandler
	{
		// Token: 0x060026EB RID: 9963 RVA: 0x0007F2AF File Offset: 0x0007D4AF
		public HtmlInputFile() : base("file")
		{
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x060026EC RID: 9964 RVA: 0x0007F2BC File Offset: 0x0007D4BC
		// (set) Token: 0x060026ED RID: 9965 RVA: 0x0007F2E4 File Offset: 0x0007D4E4
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Accept
		{
			get
			{
				string text = base.Attributes["accept"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["accept"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x060026EE RID: 9966 RVA: 0x0007F2FC File Offset: 0x0007D4FC
		// (set) Token: 0x060026EF RID: 9967 RVA: 0x0007F32A File Offset: 0x0007D52A
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int MaxLength
		{
			get
			{
				string text = base.Attributes["maxlength"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["maxlength"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x060026F0 RID: 9968 RVA: 0x0007F342 File Offset: 0x0007D542
		[WebCategory("Default")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpPostedFile PostedFile
		{
			get
			{
				return this.Context.Request.Files[this.RenderedNameAttribute];
			}
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x060026F1 RID: 9969 RVA: 0x0007F360 File Offset: 0x0007D560
		// (set) Token: 0x060026F2 RID: 9970 RVA: 0x0007F38E File Offset: 0x0007D58E
		[WebCategory("Appearance")]
		[DefaultValue(-1)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Size
		{
			get
			{
				string text = base.Attributes["size"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["size"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x060026F3 RID: 9971 RVA: 0x0007F3A8 File Offset: 0x0007D5A8
		// (set) Token: 0x060026F4 RID: 9972 RVA: 0x0007F3CB File Offset: 0x0007D5CB
		[Browsable(false)]
		public override string Value
		{
			get
			{
				HttpPostedFile postedFile = this.PostedFile;
				if (postedFile != null)
				{
					return postedFile.FileName;
				}
				return string.Empty;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("Value_Set_Not_Supported", new object[]
				{
					base.GetType().Name
				}));
			}
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x0007F3F0 File Offset: 0x0007D5F0
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x0000782E File Offset: 0x00005A2E
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return false;
		}

		// Token: 0x060026F7 RID: 9975 RVA: 0x0007F3FA File Offset: 0x0007D5FA
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x060026F8 RID: 9976 RVA: 0x00003A85 File Offset: 0x00001C85
		protected virtual void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x0007F404 File Offset: 0x0007D604
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			HtmlForm form = this.Page.Form;
			if (form != null && form.Enctype.Length == 0)
			{
				form.Enctype = "multipart/form-data";
			}
		}
	}
}
