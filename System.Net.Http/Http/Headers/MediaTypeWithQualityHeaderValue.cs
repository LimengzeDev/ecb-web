using System;

namespace System.Net.Http.Headers
{
	// Token: 0x02000026 RID: 38
	public sealed class MediaTypeWithQualityHeaderValue : MediaTypeHeaderValue, ICloneable
	{
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00009B0D File Offset: 0x00007D0D
		// (set) Token: 0x0600023F RID: 575 RVA: 0x00009B1A File Offset: 0x00007D1A
		public double? Quality
		{
			get
			{
				return HeaderUtilities.GetQuality(base.Parameters);
			}
			set
			{
				HeaderUtilities.SetQuality(base.Parameters, value);
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00009B28 File Offset: 0x00007D28
		internal MediaTypeWithQualityHeaderValue()
		{
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00009B30 File Offset: 0x00007D30
		public MediaTypeWithQualityHeaderValue(string mediaType) : base(mediaType)
		{
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00009B39 File Offset: 0x00007D39
		public MediaTypeWithQualityHeaderValue(string mediaType, double quality) : base(mediaType)
		{
			this.Quality = new double?(quality);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00009B4E File Offset: 0x00007D4E
		private MediaTypeWithQualityHeaderValue(MediaTypeWithQualityHeaderValue source) : base(source)
		{
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00009B57 File Offset: 0x00007D57
		object ICloneable.Clone()
		{
			return new MediaTypeWithQualityHeaderValue(this);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00009B60 File Offset: 0x00007D60
		public new static MediaTypeWithQualityHeaderValue Parse(string input)
		{
			int num = 0;
			return (MediaTypeWithQualityHeaderValue)MediaTypeHeaderParser.SingleValueWithQualityParser.ParseValue(input, null, ref num);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00009B84 File Offset: 0x00007D84
		public static bool TryParse(string input, out MediaTypeWithQualityHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (MediaTypeHeaderParser.SingleValueWithQualityParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (MediaTypeWithQualityHeaderValue)obj;
				return true;
			}
			return false;
		}
	}
}
