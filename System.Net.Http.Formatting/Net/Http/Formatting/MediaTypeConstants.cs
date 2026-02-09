using System;
using System.Net.Http.Headers;

namespace System.Net.Http.Formatting
{
	// Token: 0x0200003A RID: 58
	internal static class MediaTypeConstants
	{
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001EE RID: 494 RVA: 0x00008D52 File Offset: 0x00006F52
		public static MediaTypeHeaderValue ApplicationOctetStreamMediaType
		{
			get
			{
				return MediaTypeConstants._defaultApplicationOctetStreamMediaType.Clone<MediaTypeHeaderValue>();
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00008D5E File Offset: 0x00006F5E
		public static MediaTypeHeaderValue ApplicationXmlMediaType
		{
			get
			{
				return MediaTypeConstants._defaultApplicationXmlMediaType.Clone<MediaTypeHeaderValue>();
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x00008D6A File Offset: 0x00006F6A
		public static MediaTypeHeaderValue ApplicationJsonMediaType
		{
			get
			{
				return MediaTypeConstants._defaultApplicationJsonMediaType.Clone<MediaTypeHeaderValue>();
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x00008D76 File Offset: 0x00006F76
		public static MediaTypeHeaderValue TextXmlMediaType
		{
			get
			{
				return MediaTypeConstants._defaultTextXmlMediaType.Clone<MediaTypeHeaderValue>();
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x00008D82 File Offset: 0x00006F82
		public static MediaTypeHeaderValue TextJsonMediaType
		{
			get
			{
				return MediaTypeConstants._defaultTextJsonMediaType.Clone<MediaTypeHeaderValue>();
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x00008D8E File Offset: 0x00006F8E
		public static MediaTypeHeaderValue ApplicationFormUrlEncodedMediaType
		{
			get
			{
				return MediaTypeConstants._defaultApplicationFormUrlEncodedMediaType.Clone<MediaTypeHeaderValue>();
			}
		}

		// Token: 0x04000090 RID: 144
		private static readonly MediaTypeHeaderValue _defaultApplicationXmlMediaType = new MediaTypeHeaderValue("application/xml");

		// Token: 0x04000091 RID: 145
		private static readonly MediaTypeHeaderValue _defaultTextXmlMediaType = new MediaTypeHeaderValue("text/xml");

		// Token: 0x04000092 RID: 146
		private static readonly MediaTypeHeaderValue _defaultApplicationJsonMediaType = new MediaTypeHeaderValue("application/json");

		// Token: 0x04000093 RID: 147
		private static readonly MediaTypeHeaderValue _defaultTextJsonMediaType = new MediaTypeHeaderValue("text/json");

		// Token: 0x04000094 RID: 148
		private static readonly MediaTypeHeaderValue _defaultApplicationOctetStreamMediaType = new MediaTypeHeaderValue("application/octet-stream");

		// Token: 0x04000095 RID: 149
		private static readonly MediaTypeHeaderValue _defaultApplicationFormUrlEncodedMediaType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
	}
}
