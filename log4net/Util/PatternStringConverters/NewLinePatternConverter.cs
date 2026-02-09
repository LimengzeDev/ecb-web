using System;
using System.Globalization;
using log4net.Core;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000FF RID: 255
	internal sealed class NewLinePatternConverter : LiteralPatternConverter, IOptionHandler
	{
		// Token: 0x060007A4 RID: 1956 RVA: 0x0001E604 File Offset: 0x0001D604
		public void ActivateOptions()
		{
			if (string.Compare(this.Option, "DOS", true, CultureInfo.InvariantCulture) == 0)
			{
				this.Option = "\r\n";
			}
			else if (string.Compare(this.Option, "UNIX", true, CultureInfo.InvariantCulture) == 0)
			{
				this.Option = "\n";
			}
			else
			{
				this.Option = SystemInfo.NewLine;
			}
		}
	}
}
