using System;
using System.IO;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000FE RID: 254
	internal class LiteralPatternConverter : PatternConverter
	{
		// Token: 0x060007A0 RID: 1952 RVA: 0x0001E598 File Offset: 0x0001D598
		public override PatternConverter SetNext(PatternConverter pc)
		{
			LiteralPatternConverter literalPatternConverter = pc as LiteralPatternConverter;
			PatternConverter result;
			if (literalPatternConverter != null)
			{
				this.Option += literalPatternConverter.Option;
				result = this;
			}
			else
			{
				result = base.SetNext(pc);
			}
			return result;
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x0001E5DD File Offset: 0x0001D5DD
		public override void Format(TextWriter writer, object state)
		{
			writer.Write(this.Option);
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0001E5ED File Offset: 0x0001D5ED
		protected override void Convert(TextWriter writer, object state)
		{
			throw new InvalidOperationException("Should never get here because of the overridden Format method");
		}
	}
}
