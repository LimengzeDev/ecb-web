using System;
using System.Collections;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002C5 RID: 709
	internal sealed class MasterPageParser : UserControlParser
	{
		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06002002 RID: 8194 RVA: 0x00065D34 File Offset: 0x00063F34
		internal override Type DefaultBaseType
		{
			get
			{
				return typeof(MasterPage);
			}
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06002003 RID: 8195 RVA: 0x00054E4A File Offset: 0x0005304A
		internal override string DefaultDirectiveName
		{
			get
			{
				return "master";
			}
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06002004 RID: 8196 RVA: 0x00065D40 File Offset: 0x00063F40
		internal override Type DefaultFileLevelBuilderType
		{
			get
			{
				return typeof(FileLevelMasterPageControlBuilder);
			}
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06002005 RID: 8197 RVA: 0x00065D4C File Offset: 0x00063F4C
		internal Type MasterPageType
		{
			get
			{
				return this._masterPageType;
			}
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06002006 RID: 8198 RVA: 0x00065D54 File Offset: 0x00063F54
		internal CaseInsensitiveStringSet PlaceHolderList
		{
			get
			{
				if (this._placeHolderList == null)
				{
					this._placeHolderList = new CaseInsensitiveStringSet();
				}
				return this._placeHolderList;
			}
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x00003A85 File Offset: 0x00001C85
		internal override void ApplyBaseType()
		{
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x00065D6F File Offset: 0x00063F6F
		internal override RootBuilder CreateDefaultFileLevelBuilder()
		{
			return new FileLevelMasterPageControlBuilder();
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x00065D78 File Offset: 0x00063F78
		internal override void ProcessDirective(string directiveName, IDictionary directive)
		{
			if (StringUtil.EqualsIgnoreCase(directiveName, "masterType"))
			{
				if (this._masterPageType != null)
				{
					base.ProcessError(SR.GetString("Only_one_directive_allowed", new object[]
					{
						directiveName
					}));
					return;
				}
				this._masterPageType = base.GetDirectiveType(directive, directiveName);
				Util.CheckAssignableType(typeof(MasterPage), this._masterPageType);
				return;
			}
			else
			{
				if (StringUtil.EqualsIgnoreCase(directiveName, "outputcache"))
				{
					base.ProcessError(SR.GetString("Directive_not_allowed", new object[]
					{
						directiveName
					}));
					return;
				}
				base.ProcessDirective(directiveName, directive);
				return;
			}
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x00065E10 File Offset: 0x00064010
		internal override bool ProcessMainDirectiveAttribute(string deviceName, string name, string value, IDictionary parseData)
		{
			if (!(name == "masterpagefile"))
			{
				if (!(name == "outputcaching"))
				{
					return base.ProcessMainDirectiveAttribute(deviceName, name, value, parseData);
				}
				base.ProcessError(SR.GetString("Attr_not_supported_in_directive", new object[]
				{
					name,
					this.DefaultDirectiveName
				}));
				return false;
			}
			else
			{
				if (base.IsExpressionBuilderValue(value))
				{
					return false;
				}
				if (value.Length > 0)
				{
					Type referencedType = base.GetReferencedType(value);
					Util.CheckAssignableType(typeof(MasterPage), referencedType);
				}
				return false;
			}
		}

		// Token: 0x04001AC6 RID: 6854
		internal new const string defaultDirectiveName = "master";

		// Token: 0x04001AC7 RID: 6855
		private Type _masterPageType;

		// Token: 0x04001AC8 RID: 6856
		private CaseInsensitiveStringSet _placeHolderList;
	}
}
