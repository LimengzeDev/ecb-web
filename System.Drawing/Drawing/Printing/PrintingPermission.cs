using System;
using System.Security;
using System.Security.Permissions;

namespace System.Drawing.Printing
{
	// Token: 0x02000069 RID: 105
	[Serializable]
	public sealed class PrintingPermission : CodeAccessPermission, IUnrestrictedPermission
	{
		// Token: 0x060007F8 RID: 2040 RVA: 0x0002080B File Offset: 0x0001EA0B
		public PrintingPermission(PermissionState state)
		{
			if (state == PermissionState.Unrestricted)
			{
				this.printingLevel = PrintingPermissionLevel.AllPrinting;
				return;
			}
			if (state == PermissionState.None)
			{
				this.printingLevel = PrintingPermissionLevel.NoPrinting;
				return;
			}
			throw new ArgumentException(SR.GetString("InvalidPermissionState"));
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x00020839 File Offset: 0x0001EA39
		public PrintingPermission(PrintingPermissionLevel printingLevel)
		{
			PrintingPermission.VerifyPrintingLevel(printingLevel);
			this.printingLevel = printingLevel;
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x0002084E File Offset: 0x0001EA4E
		// (set) Token: 0x060007FB RID: 2043 RVA: 0x00020856 File Offset: 0x0001EA56
		public PrintingPermissionLevel Level
		{
			get
			{
				return this.printingLevel;
			}
			set
			{
				PrintingPermission.VerifyPrintingLevel(value);
				this.printingLevel = value;
			}
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00020865 File Offset: 0x0001EA65
		private static void VerifyPrintingLevel(PrintingPermissionLevel level)
		{
			if (level < PrintingPermissionLevel.NoPrinting || level > PrintingPermissionLevel.AllPrinting)
			{
				throw new ArgumentException(SR.GetString("InvalidPermissionLevel"));
			}
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0002087F File Offset: 0x0001EA7F
		public bool IsUnrestricted()
		{
			return this.printingLevel == PrintingPermissionLevel.AllPrinting;
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x0002088C File Offset: 0x0001EA8C
		public override bool IsSubsetOf(IPermission target)
		{
			if (target == null)
			{
				return this.printingLevel == PrintingPermissionLevel.NoPrinting;
			}
			PrintingPermission printingPermission = target as PrintingPermission;
			if (printingPermission == null)
			{
				throw new ArgumentException(SR.GetString("TargetNotPrintingPermission"));
			}
			return this.printingLevel <= printingPermission.printingLevel;
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x000208D4 File Offset: 0x0001EAD4
		public override IPermission Intersect(IPermission target)
		{
			if (target == null)
			{
				return null;
			}
			PrintingPermission printingPermission = target as PrintingPermission;
			if (printingPermission == null)
			{
				throw new ArgumentException(SR.GetString("TargetNotPrintingPermission"));
			}
			PrintingPermissionLevel printingPermissionLevel = (this.printingLevel < printingPermission.printingLevel) ? this.printingLevel : printingPermission.printingLevel;
			if (printingPermissionLevel == PrintingPermissionLevel.NoPrinting)
			{
				return null;
			}
			return new PrintingPermission(printingPermissionLevel);
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x00020928 File Offset: 0x0001EB28
		public override IPermission Union(IPermission target)
		{
			if (target == null)
			{
				return this.Copy();
			}
			PrintingPermission printingPermission = target as PrintingPermission;
			if (printingPermission == null)
			{
				throw new ArgumentException(SR.GetString("TargetNotPrintingPermission"));
			}
			PrintingPermissionLevel printingPermissionLevel = (this.printingLevel > printingPermission.printingLevel) ? this.printingLevel : printingPermission.printingLevel;
			if (printingPermissionLevel == PrintingPermissionLevel.NoPrinting)
			{
				return null;
			}
			return new PrintingPermission(printingPermissionLevel);
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00020981 File Offset: 0x0001EB81
		public override IPermission Copy()
		{
			return new PrintingPermission(this.printingLevel);
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00020990 File Offset: 0x0001EB90
		public override SecurityElement ToXml()
		{
			SecurityElement securityElement = new SecurityElement("IPermission");
			securityElement.AddAttribute("class", base.GetType().FullName + ", " + base.GetType().Module.Assembly.FullName.Replace('"', '\''));
			securityElement.AddAttribute("version", "1");
			if (!this.IsUnrestricted())
			{
				securityElement.AddAttribute("Level", Enum.GetName(typeof(PrintingPermissionLevel), this.printingLevel));
			}
			else
			{
				securityElement.AddAttribute("Unrestricted", "true");
			}
			return securityElement;
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00020A38 File Offset: 0x0001EC38
		public override void FromXml(SecurityElement esd)
		{
			if (esd == null)
			{
				throw new ArgumentNullException("esd");
			}
			string text = esd.Attribute("class");
			if (text == null || text.IndexOf(base.GetType().FullName) == -1)
			{
				throw new ArgumentException(SR.GetString("InvalidClassName"));
			}
			string text2 = esd.Attribute("Unrestricted");
			if (text2 != null && string.Equals(text2, "true", StringComparison.OrdinalIgnoreCase))
			{
				this.printingLevel = PrintingPermissionLevel.AllPrinting;
				return;
			}
			this.printingLevel = PrintingPermissionLevel.NoPrinting;
			string text3 = esd.Attribute("Level");
			if (text3 != null)
			{
				this.printingLevel = (PrintingPermissionLevel)Enum.Parse(typeof(PrintingPermissionLevel), text3);
			}
		}

		// Token: 0x040006EB RID: 1771
		private PrintingPermissionLevel printingLevel;
	}
}
