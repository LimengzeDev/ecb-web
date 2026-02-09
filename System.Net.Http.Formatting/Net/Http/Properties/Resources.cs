using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace System.Net.Http.Properties
{
	// Token: 0x0200002F RID: 47
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[CompilerGenerated]
	[DebuggerNonUserCode]
	internal class Resources
	{
		// Token: 0x06000147 RID: 327 RVA: 0x00006A96 File Offset: 0x00004C96
		internal Resources()
		{
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00006AA0 File Offset: 0x00004CA0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("System.Net.Http.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00006ADF File Offset: 0x00004CDF
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00006AE6 File Offset: 0x00004CE6
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00006AEE File Offset: 0x00004CEE
		internal static string AsyncResult_CallbackThrewException
		{
			get
			{
				return Resources.ResourceManager.GetString("AsyncResult_CallbackThrewException", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00006B04 File Offset: 0x00004D04
		internal static string AsyncResult_CannotGetHandleAfterEnd
		{
			get
			{
				return Resources.ResourceManager.GetString("AsyncResult_CannotGetHandleAfterEnd", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00006B1A File Offset: 0x00004D1A
		internal static string AsyncResult_MultipleCompletes
		{
			get
			{
				return Resources.ResourceManager.GetString("AsyncResult_MultipleCompletes", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00006B30 File Offset: 0x00004D30
		internal static string AsyncResult_MultipleEnds
		{
			get
			{
				return Resources.ResourceManager.GetString("AsyncResult_MultipleEnds", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00006B46 File Offset: 0x00004D46
		internal static string AsyncResult_ResultMismatch
		{
			get
			{
				return Resources.ResourceManager.GetString("AsyncResult_ResultMismatch", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00006B5C File Offset: 0x00004D5C
		internal static string CannotHaveNullInList
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotHaveNullInList", Resources.resourceCulture);
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00006B72 File Offset: 0x00004D72
		internal static string CannotUseMediaRangeForSupportedMediaType
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotUseMediaRangeForSupportedMediaType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00006B88 File Offset: 0x00004D88
		internal static string CannotUseNullValueType
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotUseNullValueType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00006B9E File Offset: 0x00004D9E
		internal static string CookieInvalidName
		{
			get
			{
				return Resources.ResourceManager.GetString("CookieInvalidName", Resources.resourceCulture);
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00006BB4 File Offset: 0x00004DB4
		internal static string CookieNull
		{
			get
			{
				return Resources.ResourceManager.GetString("CookieNull", Resources.resourceCulture);
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00006BCA File Offset: 0x00004DCA
		internal static string DelegatingHandlerArrayContainsNullItem
		{
			get
			{
				return Resources.ResourceManager.GetString("DelegatingHandlerArrayContainsNullItem", Resources.resourceCulture);
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00006BE0 File Offset: 0x00004DE0
		internal static string DelegatingHandlerArrayHasNonNullInnerHandler
		{
			get
			{
				return Resources.ResourceManager.GetString("DelegatingHandlerArrayHasNonNullInnerHandler", Resources.resourceCulture);
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00006BF6 File Offset: 0x00004DF6
		internal static string ErrorReadingFormUrlEncodedStream
		{
			get
			{
				return Resources.ResourceManager.GetString("ErrorReadingFormUrlEncodedStream", Resources.resourceCulture);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00006C0C File Offset: 0x00004E0C
		internal static string FormUrlEncodedMismatchingTypes
		{
			get
			{
				return Resources.ResourceManager.GetString("FormUrlEncodedMismatchingTypes", Resources.resourceCulture);
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00006C22 File Offset: 0x00004E22
		internal static string FormUrlEncodedParseError
		{
			get
			{
				return Resources.ResourceManager.GetString("FormUrlEncodedParseError", Resources.resourceCulture);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00006C38 File Offset: 0x00004E38
		internal static string HttpInvalidStatusCode
		{
			get
			{
				return Resources.ResourceManager.GetString("HttpInvalidStatusCode", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00006C4E File Offset: 0x00004E4E
		internal static string HttpInvalidVersion
		{
			get
			{
				return Resources.ResourceManager.GetString("HttpInvalidVersion", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600015C RID: 348 RVA: 0x00006C64 File Offset: 0x00004E64
		internal static string HttpMessageContentAlreadyRead
		{
			get
			{
				return Resources.ResourceManager.GetString("HttpMessageContentAlreadyRead", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00006C7A File Offset: 0x00004E7A
		internal static string HttpMessageContentStreamMustBeSeekable
		{
			get
			{
				return Resources.ResourceManager.GetString("HttpMessageContentStreamMustBeSeekable", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00006C90 File Offset: 0x00004E90
		internal static string HttpMessageErrorReading
		{
			get
			{
				return Resources.ResourceManager.GetString("HttpMessageErrorReading", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00006CA6 File Offset: 0x00004EA6
		internal static string HttpMessageInvalidMediaType
		{
			get
			{
				return Resources.ResourceManager.GetString("HttpMessageInvalidMediaType", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00006CBC File Offset: 0x00004EBC
		internal static string HttpMessageParserEmptyUri
		{
			get
			{
				return Resources.ResourceManager.GetString("HttpMessageParserEmptyUri", Resources.resourceCulture);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00006CD2 File Offset: 0x00004ED2
		internal static string HttpMessageParserError
		{
			get
			{
				return Resources.ResourceManager.GetString("HttpMessageParserError", Resources.resourceCulture);
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00006CE8 File Offset: 0x00004EE8
		internal static string HttpMessageParserInvalidHostCount
		{
			get
			{
				return Resources.ResourceManager.GetString("HttpMessageParserInvalidHostCount", Resources.resourceCulture);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00006CFE File Offset: 0x00004EFE
		internal static string HttpMessageParserInvalidUriScheme
		{
			get
			{
				return Resources.ResourceManager.GetString("HttpMessageParserInvalidUriScheme", Resources.resourceCulture);
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00006D14 File Offset: 0x00004F14
		internal static string InvalidArrayInsert
		{
			get
			{
				return Resources.ResourceManager.GetString("InvalidArrayInsert", Resources.resourceCulture);
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000165 RID: 357 RVA: 0x00006D2A File Offset: 0x00004F2A
		internal static string JQuery13CompatModeNotSupportNestedJson
		{
			get
			{
				return Resources.ResourceManager.GetString("JQuery13CompatModeNotSupportNestedJson", Resources.resourceCulture);
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00006D40 File Offset: 0x00004F40
		internal static string MaxDepthExceeded
		{
			get
			{
				return Resources.ResourceManager.GetString("MaxDepthExceeded", Resources.resourceCulture);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00006D56 File Offset: 0x00004F56
		internal static string MaxHttpCollectionKeyLimitReached
		{
			get
			{
				return Resources.ResourceManager.GetString("MaxHttpCollectionKeyLimitReached", Resources.resourceCulture);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00006D6C File Offset: 0x00004F6C
		internal static string MediaTypeFormatterCannotRead
		{
			get
			{
				return Resources.ResourceManager.GetString("MediaTypeFormatterCannotRead", Resources.resourceCulture);
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00006D82 File Offset: 0x00004F82
		internal static string MediaTypeFormatterCannotReadSync
		{
			get
			{
				return Resources.ResourceManager.GetString("MediaTypeFormatterCannotReadSync", Resources.resourceCulture);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00006D98 File Offset: 0x00004F98
		internal static string MediaTypeFormatterCannotWrite
		{
			get
			{
				return Resources.ResourceManager.GetString("MediaTypeFormatterCannotWrite", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00006DAE File Offset: 0x00004FAE
		internal static string MediaTypeFormatterCannotWriteSync
		{
			get
			{
				return Resources.ResourceManager.GetString("MediaTypeFormatterCannotWriteSync", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00006DC4 File Offset: 0x00004FC4
		internal static string MediaTypeFormatterNoEncoding
		{
			get
			{
				return Resources.ResourceManager.GetString("MediaTypeFormatterNoEncoding", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00006DDA File Offset: 0x00004FDA
		internal static string MimeMultipartParserBadBoundary
		{
			get
			{
				return Resources.ResourceManager.GetString("MimeMultipartParserBadBoundary", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00006DF0 File Offset: 0x00004FF0
		internal static string MultipartFormDataStreamProviderNoContentDisposition
		{
			get
			{
				return Resources.ResourceManager.GetString("MultipartFormDataStreamProviderNoContentDisposition", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00006E06 File Offset: 0x00005006
		internal static string MultipartStreamProviderInvalidLocalFileName
		{
			get
			{
				return Resources.ResourceManager.GetString("MultipartStreamProviderInvalidLocalFileName", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00006E1C File Offset: 0x0000501C
		internal static string NestedBracketNotValid
		{
			get
			{
				return Resources.ResourceManager.GetString("NestedBracketNotValid", Resources.resourceCulture);
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00006E32 File Offset: 0x00005032
		internal static string NonNullUriRequiredForMediaTypeMapping
		{
			get
			{
				return Resources.ResourceManager.GetString("NonNullUriRequiredForMediaTypeMapping", Resources.resourceCulture);
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00006E48 File Offset: 0x00005048
		internal static string NoReadSerializerAvailable
		{
			get
			{
				return Resources.ResourceManager.GetString("NoReadSerializerAvailable", Resources.resourceCulture);
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00006E5E File Offset: 0x0000505E
		internal static string ObjectAndTypeDisagree
		{
			get
			{
				return Resources.ResourceManager.GetString("ObjectAndTypeDisagree", Resources.resourceCulture);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00006E74 File Offset: 0x00005074
		internal static string ObjectContent_FormatterCannotWriteType
		{
			get
			{
				return Resources.ResourceManager.GetString("ObjectContent_FormatterCannotWriteType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000175 RID: 373 RVA: 0x00006E8A File Offset: 0x0000508A
		internal static string QueryStringNameShouldNotNull
		{
			get
			{
				return Resources.ResourceManager.GetString("QueryStringNameShouldNotNull", Resources.resourceCulture);
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00006EA0 File Offset: 0x000050A0
		internal static string ReadAsMimeMultipartArgumentNoBoundary
		{
			get
			{
				return Resources.ResourceManager.GetString("ReadAsMimeMultipartArgumentNoBoundary", Resources.resourceCulture);
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00006EB6 File Offset: 0x000050B6
		internal static string ReadAsMimeMultipartArgumentNoContentType
		{
			get
			{
				return Resources.ResourceManager.GetString("ReadAsMimeMultipartArgumentNoContentType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00006ECC File Offset: 0x000050CC
		internal static string ReadAsMimeMultipartArgumentNoMultipart
		{
			get
			{
				return Resources.ResourceManager.GetString("ReadAsMimeMultipartArgumentNoMultipart", Resources.resourceCulture);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00006EE2 File Offset: 0x000050E2
		internal static string ReadAsMimeMultipartErrorReading
		{
			get
			{
				return Resources.ResourceManager.GetString("ReadAsMimeMultipartErrorReading", Resources.resourceCulture);
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00006EF8 File Offset: 0x000050F8
		internal static string ReadAsMimeMultipartErrorWriting
		{
			get
			{
				return Resources.ResourceManager.GetString("ReadAsMimeMultipartErrorWriting", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00006F0E File Offset: 0x0000510E
		internal static string ReadAsMimeMultipartHeaderParseError
		{
			get
			{
				return Resources.ResourceManager.GetString("ReadAsMimeMultipartHeaderParseError", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00006F24 File Offset: 0x00005124
		internal static string ReadAsMimeMultipartParseError
		{
			get
			{
				return Resources.ResourceManager.GetString("ReadAsMimeMultipartParseError", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00006F3A File Offset: 0x0000513A
		internal static string ReadAsMimeMultipartStreamProviderException
		{
			get
			{
				return Resources.ResourceManager.GetString("ReadAsMimeMultipartStreamProviderException", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00006F50 File Offset: 0x00005150
		internal static string ReadAsMimeMultipartStreamProviderNull
		{
			get
			{
				return Resources.ResourceManager.GetString("ReadAsMimeMultipartStreamProviderNull", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00006F66 File Offset: 0x00005166
		internal static string ReadAsMimeMultipartStreamProviderReadOnly
		{
			get
			{
				return Resources.ResourceManager.GetString("ReadAsMimeMultipartStreamProviderReadOnly", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00006F7C File Offset: 0x0000517C
		internal static string ReadAsMimeMultipartUnexpectedTermination
		{
			get
			{
				return Resources.ResourceManager.GetString("ReadAsMimeMultipartUnexpectedTermination", Resources.resourceCulture);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00006F92 File Offset: 0x00005192
		internal static string SerializerCannotSerializeType
		{
			get
			{
				return Resources.ResourceManager.GetString("SerializerCannotSerializeType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00006FA8 File Offset: 0x000051A8
		internal static string UndefinedMediaType
		{
			get
			{
				return Resources.ResourceManager.GetString("UndefinedMediaType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00006FBE File Offset: 0x000051BE
		internal static string UnMatchedBracketNotValid
		{
			get
			{
				return Resources.ResourceManager.GetString("UnMatchedBracketNotValid", Resources.resourceCulture);
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00006FD4 File Offset: 0x000051D4
		internal static string UnsupportedIndent
		{
			get
			{
				return Resources.ResourceManager.GetString("UnsupportedIndent", Resources.resourceCulture);
			}
		}

		// Token: 0x04000059 RID: 89
		private static ResourceManager resourceMan;

		// Token: 0x0400005A RID: 90
		private static CultureInfo resourceCulture;
	}
}
