using System;
using System.ComponentModel.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	// Token: 0x0200001C RID: 28
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public sealed class ControlParser
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x0000362F File Offset: 0x0000182F
		private ControlParser()
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00006D04 File Offset: 0x00004F04
		public static Control ParseControl(IDesignerHost designerHost, string controlText)
		{
			if (designerHost == null)
			{
				throw new ArgumentNullException("designerHost");
			}
			if (controlText == null || controlText.Length == 0)
			{
				throw new ArgumentNullException("controlText");
			}
			return ControlSerializer.DeserializeControl(controlText, designerHost);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00006D31 File Offset: 0x00004F31
		internal static Control ParseControl(IDesignerHost designerHost, string controlText, bool applyTheme)
		{
			if (designerHost == null)
			{
				throw new ArgumentNullException("designerHost");
			}
			if (controlText == null || controlText.Length == 0)
			{
				throw new ArgumentNullException("controlText");
			}
			return ControlSerializer.DeserializeControlInternal(controlText, designerHost, applyTheme);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00006D60 File Offset: 0x00004F60
		public static Control ParseControl(IDesignerHost designerHost, string controlText, string directives)
		{
			if (designerHost == null)
			{
				throw new ArgumentNullException("designerHost");
			}
			if (controlText == null || controlText.Length == 0)
			{
				throw new ArgumentNullException("controlText");
			}
			if (directives != null && directives.Length != 0)
			{
				controlText = directives + controlText;
			}
			return ControlSerializer.DeserializeControl(controlText, designerHost);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00006DAC File Offset: 0x00004FAC
		public static Control[] ParseControls(IDesignerHost designerHost, string controlText)
		{
			if (designerHost == null)
			{
				throw new ArgumentNullException("designerHost");
			}
			if (controlText == null || controlText.Length == 0)
			{
				throw new ArgumentNullException("controlText");
			}
			return ControlSerializer.DeserializeControls(controlText, designerHost);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00006DD9 File Offset: 0x00004FD9
		public static ITemplate ParseTemplate(IDesignerHost designerHost, string templateText)
		{
			if (designerHost == null)
			{
				throw new ArgumentNullException("designerHost");
			}
			return ControlSerializer.DeserializeTemplate(templateText, designerHost);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00006DD9 File Offset: 0x00004FD9
		public static ITemplate ParseTemplate(IDesignerHost designerHost, string templateText, string directives)
		{
			if (designerHost == null)
			{
				throw new ArgumentNullException("designerHost");
			}
			return ControlSerializer.DeserializeTemplate(templateText, designerHost);
		}
	}
}
