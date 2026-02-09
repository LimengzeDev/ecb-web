using System;

namespace System.Web.UI
{
	// Token: 0x020002DE RID: 734
	internal class FileLevelPageThemeBuilder : RootBuilder
	{
		// Token: 0x06002236 RID: 8758 RVA: 0x0006FE39 File Offset: 0x0006E039
		public override void AppendLiteralString(string s)
		{
			if (s != null && !Util.IsWhiteSpaceString(s))
			{
				throw new HttpException(SR.GetString("Literal_content_not_allowed", new object[]
				{
					SR.GetString("Page_theme_skin_file"),
					s.Trim()
				}));
			}
			base.AppendLiteralString(s);
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x0006FE7C File Offset: 0x0006E07C
		public override void AppendSubBuilder(ControlBuilder subBuilder)
		{
			Type controlType = subBuilder.ControlType;
			if (!typeof(Control).IsAssignableFrom(controlType))
			{
				throw new HttpException(SR.GetString("Page_theme_only_controls_allowed", new object[]
				{
					(controlType == null) ? string.Empty : controlType.ToString()
				}));
			}
			if (base.InPageTheme && !ThemeableAttribute.IsTypeThemeable(subBuilder.ControlType))
			{
				throw new HttpParseException(SR.GetString("Type_theme_disabled", new object[]
				{
					subBuilder.ControlType.FullName
				}), null, subBuilder.VirtualPath, null, subBuilder.Line);
			}
			base.AppendSubBuilder(subBuilder);
		}
	}
}
