using System;
using System.Net.Http.Headers;

namespace System.Net.Http.Formatting
{
	// Token: 0x0200003F RID: 63
	internal class ParsedMediaTypeHeaderValue
	{
		// Token: 0x0600020E RID: 526 RVA: 0x00009344 File Offset: 0x00007544
		public ParsedMediaTypeHeaderValue(MediaTypeHeaderValue mediaType)
		{
			string[] array = mediaType.MediaType.Split(new char[]
			{
				'/'
			});
			this._type = array[0];
			this._subType = array[1];
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600020F RID: 527 RVA: 0x00009382 File Offset: 0x00007582
		public string Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000210 RID: 528 RVA: 0x0000938A File Offset: 0x0000758A
		public string Subtype
		{
			get
			{
				return this._subType;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000211 RID: 529 RVA: 0x00009394 File Offset: 0x00007594
		public bool IsAllMediaRange
		{
			get
			{
				if (this._isAllMediaRange == null)
				{
					this._isAllMediaRange = new bool?(this.IsSubtypeMediaRange && string.Equals("*", this.Type, StringComparison.Ordinal));
				}
				return this._isAllMediaRange.Value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000212 RID: 530 RVA: 0x000093E0 File Offset: 0x000075E0
		public bool IsSubtypeMediaRange
		{
			get
			{
				if (this._isSubtypeMediaRange == null)
				{
					this._isSubtypeMediaRange = new bool?(string.Equals("*", this.Subtype, StringComparison.Ordinal));
				}
				return this._isSubtypeMediaRange.Value;
			}
		}

		// Token: 0x04000099 RID: 153
		private const string MediaRangeAsterisk = "*";

		// Token: 0x0400009A RID: 154
		private const char MediaTypeSubtypeDelimiter = '/';

		// Token: 0x0400009B RID: 155
		private string _type;

		// Token: 0x0400009C RID: 156
		private string _subType;

		// Token: 0x0400009D RID: 157
		private bool? _isAllMediaRange;

		// Token: 0x0400009E RID: 158
		private bool? _isSubtypeMediaRange;
	}
}
