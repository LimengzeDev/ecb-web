using System;
using System.Text;
using System.Threading;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000051 RID: 81
	public sealed class ZipConstants
	{
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000314 RID: 788 RVA: 0x00012630 File Offset: 0x00011630
		// (set) Token: 0x06000315 RID: 789 RVA: 0x00012644 File Offset: 0x00011644
		public static int DefaultCodePage
		{
			get
			{
				return ZipConstants.defaultCodePage;
			}
			set
			{
				ZipConstants.defaultCodePage = value;
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00012658 File Offset: 0x00011658
		public static string ConvertToString(byte[] data, int count)
		{
			if (data == null)
			{
				return string.Empty;
			}
			return Encoding.GetEncoding(ZipConstants.DefaultCodePage).GetString(data, 0, count);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00012680 File Offset: 0x00011680
		public static string ConvertToString(byte[] data)
		{
			if (data == null)
			{
				return string.Empty;
			}
			return ZipConstants.ConvertToString(data, data.Length);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x000126A0 File Offset: 0x000116A0
		public static string ConvertToStringExt(int flags, byte[] data, int count)
		{
			if (data == null)
			{
				return string.Empty;
			}
			if ((flags & 2048) != 0)
			{
				return Encoding.UTF8.GetString(data, 0, count);
			}
			return ZipConstants.ConvertToString(data, count);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x000126D4 File Offset: 0x000116D4
		public static string ConvertToStringExt(int flags, byte[] data)
		{
			if (data == null)
			{
				return string.Empty;
			}
			if ((flags & 2048) != 0)
			{
				return Encoding.UTF8.GetString(data, 0, data.Length);
			}
			return ZipConstants.ConvertToString(data, data.Length);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0001270C File Offset: 0x0001170C
		public static byte[] ConvertToArray(string str)
		{
			if (str == null)
			{
				return new byte[0];
			}
			return Encoding.GetEncoding(ZipConstants.DefaultCodePage).GetBytes(str);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00012734 File Offset: 0x00011734
		public static byte[] ConvertToArray(int flags, string str)
		{
			if (str == null)
			{
				return new byte[0];
			}
			if ((flags & 2048) != 0)
			{
				return Encoding.UTF8.GetBytes(str);
			}
			return ZipConstants.ConvertToArray(str);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00012768 File Offset: 0x00011768
		private ZipConstants()
		{
		}

		// Token: 0x04000237 RID: 567
		public const int VersionMadeBy = 51;

		// Token: 0x04000238 RID: 568
		[Obsolete("Use VersionMadeBy instead")]
		public const int VERSION_MADE_BY = 51;

		// Token: 0x04000239 RID: 569
		public const int VersionStrongEncryption = 50;

		// Token: 0x0400023A RID: 570
		[Obsolete("Use VersionStrongEncryption instead")]
		public const int VERSION_STRONG_ENCRYPTION = 50;

		// Token: 0x0400023B RID: 571
		public const int VERSION_AES = 51;

		// Token: 0x0400023C RID: 572
		public const int VersionZip64 = 45;

		// Token: 0x0400023D RID: 573
		public const int LocalHeaderBaseSize = 30;

		// Token: 0x0400023E RID: 574
		[Obsolete("Use LocalHeaderBaseSize instead")]
		public const int LOCHDR = 30;

		// Token: 0x0400023F RID: 575
		public const int Zip64DataDescriptorSize = 24;

		// Token: 0x04000240 RID: 576
		public const int DataDescriptorSize = 16;

		// Token: 0x04000241 RID: 577
		[Obsolete("Use DataDescriptorSize instead")]
		public const int EXTHDR = 16;

		// Token: 0x04000242 RID: 578
		public const int CentralHeaderBaseSize = 46;

		// Token: 0x04000243 RID: 579
		[Obsolete("Use CentralHeaderBaseSize instead")]
		public const int CENHDR = 46;

		// Token: 0x04000244 RID: 580
		public const int EndOfCentralRecordBaseSize = 22;

		// Token: 0x04000245 RID: 581
		[Obsolete("Use EndOfCentralRecordBaseSize instead")]
		public const int ENDHDR = 22;

		// Token: 0x04000246 RID: 582
		public const int CryptoHeaderSize = 12;

		// Token: 0x04000247 RID: 583
		[Obsolete("Use CryptoHeaderSize instead")]
		public const int CRYPTO_HEADER_SIZE = 12;

		// Token: 0x04000248 RID: 584
		public const int LocalHeaderSignature = 67324752;

		// Token: 0x04000249 RID: 585
		[Obsolete("Use LocalHeaderSignature instead")]
		public const int LOCSIG = 67324752;

		// Token: 0x0400024A RID: 586
		public const int SpanningSignature = 134695760;

		// Token: 0x0400024B RID: 587
		[Obsolete("Use SpanningSignature instead")]
		public const int SPANNINGSIG = 134695760;

		// Token: 0x0400024C RID: 588
		public const int SpanningTempSignature = 808471376;

		// Token: 0x0400024D RID: 589
		[Obsolete("Use SpanningTempSignature instead")]
		public const int SPANTEMPSIG = 808471376;

		// Token: 0x0400024E RID: 590
		public const int DataDescriptorSignature = 134695760;

		// Token: 0x0400024F RID: 591
		[Obsolete("Use DataDescriptorSignature instead")]
		public const int EXTSIG = 134695760;

		// Token: 0x04000250 RID: 592
		[Obsolete("Use CentralHeaderSignature instead")]
		public const int CENSIG = 33639248;

		// Token: 0x04000251 RID: 593
		public const int CentralHeaderSignature = 33639248;

		// Token: 0x04000252 RID: 594
		public const int Zip64CentralFileHeaderSignature = 101075792;

		// Token: 0x04000253 RID: 595
		[Obsolete("Use Zip64CentralFileHeaderSignature instead")]
		public const int CENSIG64 = 101075792;

		// Token: 0x04000254 RID: 596
		public const int Zip64CentralDirLocatorSignature = 117853008;

		// Token: 0x04000255 RID: 597
		public const int ArchiveExtraDataSignature = 117853008;

		// Token: 0x04000256 RID: 598
		public const int CentralHeaderDigitalSignature = 84233040;

		// Token: 0x04000257 RID: 599
		[Obsolete("Use CentralHeaderDigitalSignaure instead")]
		public const int CENDIGITALSIG = 84233040;

		// Token: 0x04000258 RID: 600
		public const int EndOfCentralDirectorySignature = 101010256;

		// Token: 0x04000259 RID: 601
		[Obsolete("Use EndOfCentralDirectorySignature instead")]
		public const int ENDSIG = 101010256;

		// Token: 0x0400025A RID: 602
		private static int defaultCodePage = Thread.CurrentThread.CurrentCulture.TextInfo.OEMCodePage;
	}
}
