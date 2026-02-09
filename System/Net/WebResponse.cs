using System;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x0200018B RID: 395
	[__DynamicallyInvokable]
	[Serializable]
	public abstract class WebResponse : MarshalByRefObject, ISerializable, IDisposable
	{
		// Token: 0x06000F11 RID: 3857 RVA: 0x0004E4F5 File Offset: 0x0004C6F5
		[__DynamicallyInvokable]
		protected WebResponse()
		{
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x0004E4FD File Offset: 0x0004C6FD
		protected WebResponse(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x0004E505 File Offset: 0x0004C705
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			this.GetObjectData(serializationInfo, streamingContext);
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x0004E50F File Offset: 0x0004C70F
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x0004E511 File Offset: 0x0004C711
		public virtual void Close()
		{
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x0004E513 File Offset: 0x0004C713
		[__DynamicallyInvokable]
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x0004E524 File Offset: 0x0004C724
		[__DynamicallyInvokable]
		protected virtual void Dispose(bool disposing)
		{
			if (!disposing)
			{
				return;
			}
			try
			{
				this.Close();
			}
			catch
			{
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000F18 RID: 3864 RVA: 0x0004E554 File Offset: 0x0004C754
		public virtual bool IsFromCache
		{
			get
			{
				return this.m_IsFromCache;
			}
		}

		// Token: 0x17000355 RID: 853
		// (set) Token: 0x06000F19 RID: 3865 RVA: 0x0004E55C File Offset: 0x0004C75C
		internal bool InternalSetFromCache
		{
			set
			{
				this.m_IsFromCache = value;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000F1A RID: 3866 RVA: 0x0004E565 File Offset: 0x0004C765
		internal virtual bool IsCacheFresh
		{
			get
			{
				return this.m_IsCacheFresh;
			}
		}

		// Token: 0x17000357 RID: 855
		// (set) Token: 0x06000F1B RID: 3867 RVA: 0x0004E56D File Offset: 0x0004C76D
		internal bool InternalSetIsCacheFresh
		{
			set
			{
				this.m_IsCacheFresh = value;
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x0004E576 File Offset: 0x0004C776
		public virtual bool IsMutuallyAuthenticated
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x0004E579 File Offset: 0x0004C779
		// (set) Token: 0x06000F1E RID: 3870 RVA: 0x0004E580 File Offset: 0x0004C780
		[__DynamicallyInvokable]
		public virtual long ContentLength
		{
			[__DynamicallyInvokable]
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000F1F RID: 3871 RVA: 0x0004E587 File Offset: 0x0004C787
		// (set) Token: 0x06000F20 RID: 3872 RVA: 0x0004E58E File Offset: 0x0004C78E
		[__DynamicallyInvokable]
		public virtual string ContentType
		{
			[__DynamicallyInvokable]
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x0004E595 File Offset: 0x0004C795
		[__DynamicallyInvokable]
		public virtual Stream GetResponseStream()
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000F22 RID: 3874 RVA: 0x0004E59C File Offset: 0x0004C79C
		[__DynamicallyInvokable]
		public virtual Uri ResponseUri
		{
			[__DynamicallyInvokable]
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000F23 RID: 3875 RVA: 0x0004E5A3 File Offset: 0x0004C7A3
		[__DynamicallyInvokable]
		public virtual WebHeaderCollection Headers
		{
			[__DynamicallyInvokable]
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000F24 RID: 3876 RVA: 0x0004E5AA File Offset: 0x0004C7AA
		[__DynamicallyInvokable]
		public virtual bool SupportsHeaders
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x04001286 RID: 4742
		private bool m_IsCacheFresh;

		// Token: 0x04001287 RID: 4743
		private bool m_IsFromCache;
	}
}
