using System;
using System.Collections;
using System.Reflection;

namespace System.Web.UI
{
	// Token: 0x02000258 RID: 600
	internal sealed class CollectionBuilder : ControlBuilder
	{
		// Token: 0x06001BA6 RID: 7078 RVA: 0x0005720C File Offset: 0x0005540C
		internal CollectionBuilder(bool ignoreUnknownContent)
		{
			this._ignoreUnknownContent = ignoreUnknownContent;
		}

		// Token: 0x06001BA7 RID: 7079 RVA: 0x0005721C File Offset: 0x0005541C
		public override void Init(TemplateParser parser, ControlBuilder parentBuilder, Type type, string tagName, string ID, IDictionary attribs)
		{
			base.Init(parser, parentBuilder, type, tagName, ID, attribs);
			PropertyInfo property = TargetFrameworkUtil.GetProperty(parentBuilder.ControlType, tagName, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, null, false);
			base.SetControlType(property.PropertyType);
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public;
			property = TargetFrameworkUtil.GetProperty(base.ControlType, "Item", bindingAttr, null, new Type[]
			{
				typeof(int)
			}, false);
			if (property == null)
			{
				property = TargetFrameworkUtil.GetProperty(base.ControlType, "Item", bindingAttr, null, null, false);
			}
			if (property != null)
			{
				this._itemType = property.PropertyType;
			}
		}

		// Token: 0x06001BA8 RID: 7080 RVA: 0x00004441 File Offset: 0x00002641
		public override object BuildObject()
		{
			return this;
		}

		// Token: 0x06001BA9 RID: 7081 RVA: 0x000572B4 File Offset: 0x000554B4
		public override Type GetChildControlType(string tagName, IDictionary attribs)
		{
			Type type = base.Parser.MapStringToType(tagName, attribs);
			if (!(this._itemType != null) || this._itemType.IsAssignableFrom(type))
			{
				return type;
			}
			if (this._ignoreUnknownContent)
			{
				return null;
			}
			string text = string.Empty;
			if (base.ControlType != null)
			{
				text = base.ControlType.FullName;
			}
			else
			{
				text = base.TagName;
			}
			throw new HttpException(SR.GetString("Invalid_collection_item_type", new string[]
			{
				text,
				this._itemType.FullName,
				tagName,
				type.FullName
			}));
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x00057354 File Offset: 0x00055554
		public override void AppendLiteralString(string s)
		{
			if (this._ignoreUnknownContent)
			{
				return;
			}
			if (!Util.IsWhiteSpaceString(s))
			{
				throw new HttpException(SR.GetString("Literal_content_not_allowed", new object[]
				{
					base.ControlType.FullName,
					s.Trim()
				}));
			}
		}

		// Token: 0x040018CA RID: 6346
		private Type _itemType;

		// Token: 0x040018CB RID: 6347
		private bool _ignoreUnknownContent;
	}
}
