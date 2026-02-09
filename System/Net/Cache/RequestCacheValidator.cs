using System;
using System.IO;

namespace System.Net.Cache
{
	// Token: 0x02000318 RID: 792
	internal abstract class RequestCacheValidator
	{
		// Token: 0x06001C17 RID: 7191
		internal abstract RequestCacheValidator CreateValidator();

		// Token: 0x06001C18 RID: 7192 RVA: 0x00085BB5 File Offset: 0x00083DB5
		protected RequestCacheValidator(bool strictCacheErrors, TimeSpan unspecifiedMaxAge)
		{
			this._StrictCacheErrors = strictCacheErrors;
			this._UnspecifiedMaxAge = unspecifiedMaxAge;
			this._ValidationStatus = CacheValidationStatus.DoNotUseCache;
			this._CacheFreshnessStatus = CacheFreshnessStatus.Undefined;
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06001C19 RID: 7193 RVA: 0x00085BD9 File Offset: 0x00083DD9
		internal bool StrictCacheErrors
		{
			get
			{
				return this._StrictCacheErrors;
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06001C1A RID: 7194 RVA: 0x00085BE1 File Offset: 0x00083DE1
		internal TimeSpan UnspecifiedMaxAge
		{
			get
			{
				return this._UnspecifiedMaxAge;
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06001C1B RID: 7195 RVA: 0x00085BE9 File Offset: 0x00083DE9
		protected internal Uri Uri
		{
			get
			{
				return this._Uri;
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06001C1C RID: 7196 RVA: 0x00085BF1 File Offset: 0x00083DF1
		protected internal WebRequest Request
		{
			get
			{
				return this._Request;
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06001C1D RID: 7197 RVA: 0x00085BF9 File Offset: 0x00083DF9
		protected internal WebResponse Response
		{
			get
			{
				return this._Response;
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06001C1E RID: 7198 RVA: 0x00085C01 File Offset: 0x00083E01
		protected internal RequestCachePolicy Policy
		{
			get
			{
				return this._Policy;
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06001C1F RID: 7199 RVA: 0x00085C09 File Offset: 0x00083E09
		protected internal int ResponseCount
		{
			get
			{
				return this._ResponseCount;
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06001C20 RID: 7200 RVA: 0x00085C11 File Offset: 0x00083E11
		protected internal CacheValidationStatus ValidationStatus
		{
			get
			{
				return this._ValidationStatus;
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06001C21 RID: 7201 RVA: 0x00085C19 File Offset: 0x00083E19
		protected internal CacheFreshnessStatus CacheFreshnessStatus
		{
			get
			{
				return this._CacheFreshnessStatus;
			}
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06001C22 RID: 7202 RVA: 0x00085C21 File Offset: 0x00083E21
		protected internal RequestCacheEntry CacheEntry
		{
			get
			{
				return this._CacheEntry;
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06001C23 RID: 7203 RVA: 0x00085C29 File Offset: 0x00083E29
		// (set) Token: 0x06001C24 RID: 7204 RVA: 0x00085C31 File Offset: 0x00083E31
		protected internal Stream CacheStream
		{
			get
			{
				return this._CacheStream;
			}
			set
			{
				this._CacheStream = value;
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06001C25 RID: 7205 RVA: 0x00085C3A File Offset: 0x00083E3A
		// (set) Token: 0x06001C26 RID: 7206 RVA: 0x00085C42 File Offset: 0x00083E42
		protected internal long CacheStreamOffset
		{
			get
			{
				return this._CacheStreamOffset;
			}
			set
			{
				this._CacheStreamOffset = value;
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06001C27 RID: 7207 RVA: 0x00085C4B File Offset: 0x00083E4B
		// (set) Token: 0x06001C28 RID: 7208 RVA: 0x00085C53 File Offset: 0x00083E53
		protected internal long CacheStreamLength
		{
			get
			{
				return this._CacheStreamLength;
			}
			set
			{
				this._CacheStreamLength = value;
			}
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06001C29 RID: 7209 RVA: 0x00085C5C File Offset: 0x00083E5C
		protected internal string CacheKey
		{
			get
			{
				return this._CacheKey;
			}
		}

		// Token: 0x06001C2A RID: 7210
		protected internal abstract CacheValidationStatus ValidateRequest();

		// Token: 0x06001C2B RID: 7211
		protected internal abstract CacheFreshnessStatus ValidateFreshness();

		// Token: 0x06001C2C RID: 7212
		protected internal abstract CacheValidationStatus ValidateCache();

		// Token: 0x06001C2D RID: 7213
		protected internal abstract CacheValidationStatus ValidateResponse();

		// Token: 0x06001C2E RID: 7214
		protected internal abstract CacheValidationStatus RevalidateCache();

		// Token: 0x06001C2F RID: 7215
		protected internal abstract CacheValidationStatus UpdateCache();

		// Token: 0x06001C30 RID: 7216 RVA: 0x00085C64 File Offset: 0x00083E64
		protected internal virtual void FailRequest(WebExceptionStatus webStatus)
		{
			if (Logging.On)
			{
				Logging.PrintError(Logging.RequestCache, SR.GetString("net_log_cache_failing_request_with_exception", new object[]
				{
					webStatus.ToString()
				}));
			}
			if (webStatus == WebExceptionStatus.CacheEntryNotFound)
			{
				throw ExceptionHelper.CacheEntryNotFoundException;
			}
			if (webStatus == WebExceptionStatus.RequestProhibitedByCachePolicy)
			{
				throw ExceptionHelper.RequestProhibitedByCachePolicyException;
			}
			throw new WebException(NetRes.GetWebStatusString("net_requestaborted", webStatus), webStatus);
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x00085CCC File Offset: 0x00083ECC
		internal void FetchRequest(Uri uri, WebRequest request)
		{
			this._Request = request;
			this._Policy = request.CachePolicy;
			this._Response = null;
			this._ResponseCount = 0;
			this._ValidationStatus = CacheValidationStatus.DoNotUseCache;
			this._CacheFreshnessStatus = CacheFreshnessStatus.Undefined;
			this._CacheStream = null;
			this._CacheStreamOffset = 0L;
			this._CacheStreamLength = 0L;
			if (!uri.Equals(this._Uri))
			{
				this._CacheKey = uri.GetParts(UriComponents.AbsoluteUri, UriFormat.Unescaped);
			}
			this._Uri = uri;
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x00085D43 File Offset: 0x00083F43
		internal void FetchCacheEntry(RequestCacheEntry fetchEntry)
		{
			this._CacheEntry = fetchEntry;
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x00085D4C File Offset: 0x00083F4C
		internal void FetchResponse(WebResponse fetchResponse)
		{
			this._ResponseCount++;
			this._Response = fetchResponse;
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x00085D63 File Offset: 0x00083F63
		internal void SetFreshnessStatus(CacheFreshnessStatus status)
		{
			this._CacheFreshnessStatus = status;
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x00085D6C File Offset: 0x00083F6C
		internal void SetValidationStatus(CacheValidationStatus status)
		{
			this._ValidationStatus = status;
		}

		// Token: 0x04001B67 RID: 7015
		internal WebRequest _Request;

		// Token: 0x04001B68 RID: 7016
		internal WebResponse _Response;

		// Token: 0x04001B69 RID: 7017
		internal Stream _CacheStream;

		// Token: 0x04001B6A RID: 7018
		private RequestCachePolicy _Policy;

		// Token: 0x04001B6B RID: 7019
		private Uri _Uri;

		// Token: 0x04001B6C RID: 7020
		private string _CacheKey;

		// Token: 0x04001B6D RID: 7021
		private RequestCacheEntry _CacheEntry;

		// Token: 0x04001B6E RID: 7022
		private int _ResponseCount;

		// Token: 0x04001B6F RID: 7023
		private CacheValidationStatus _ValidationStatus;

		// Token: 0x04001B70 RID: 7024
		private CacheFreshnessStatus _CacheFreshnessStatus;

		// Token: 0x04001B71 RID: 7025
		private long _CacheStreamOffset;

		// Token: 0x04001B72 RID: 7026
		private long _CacheStreamLength;

		// Token: 0x04001B73 RID: 7027
		private bool _StrictCacheErrors;

		// Token: 0x04001B74 RID: 7028
		private TimeSpan _UnspecifiedMaxAge;
	}
}
