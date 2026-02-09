using System;
using System.IO;
using System.Runtime.Serialization;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public abstract class AbstractBuilderLite<TMessage, TBuilder> : IBuilderLite<TMessage, TBuilder>, IBuilderLite, ISerializable where TMessage : AbstractMessageLite<TMessage, TBuilder> where TBuilder : AbstractBuilderLite<TMessage, TBuilder>
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001C RID: 28
		protected abstract TBuilder ThisBuilder { get; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001D RID: 29
		public abstract bool IsInitialized { get; }

		// Token: 0x0600001E RID: 30
		public abstract TBuilder Clear();

		// Token: 0x0600001F RID: 31
		public abstract TBuilder Clone();

		// Token: 0x06000020 RID: 32
		public abstract TMessage Build();

		// Token: 0x06000021 RID: 33
		public abstract TMessage BuildPartial();

		// Token: 0x06000022 RID: 34
		public abstract TBuilder MergeFrom(IMessageLite other);

		// Token: 0x06000023 RID: 35
		public abstract TBuilder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry);

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000024 RID: 36
		public abstract TMessage DefaultInstanceForType { get; }

		// Token: 0x06000025 RID: 37 RVA: 0x000020D0 File Offset: 0x000002D0
		public virtual TBuilder MergeFrom(ICodedInputStream input)
		{
			return this.MergeFrom(input, ExtensionRegistry.CreateInstance());
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000020DE File Offset: 0x000002DE
		public TBuilder MergeDelimitedFrom(Stream input)
		{
			return this.MergeDelimitedFrom(input, ExtensionRegistry.CreateInstance());
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000020EC File Offset: 0x000002EC
		public TBuilder MergeDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			int size = (int)CodedInputStream.ReadRawVarint32(input);
			Stream input2 = new AbstractBuilderLite<TMessage, TBuilder>.LimitedInputStream(input, size);
			return this.MergeFrom(input2, extensionRegistry);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002110 File Offset: 0x00000310
		public TBuilder MergeFrom(ByteString data)
		{
			return this.MergeFrom(data, ExtensionRegistry.CreateInstance());
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002120 File Offset: 0x00000320
		public TBuilder MergeFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			CodedInputStream codedInputStream = data.CreateCodedInput();
			this.MergeFrom(codedInputStream, extensionRegistry);
			codedInputStream.CheckLastTagWas(0U);
			return this.ThisBuilder;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000214C File Offset: 0x0000034C
		public TBuilder MergeFrom(byte[] data)
		{
			CodedInputStream codedInputStream = CodedInputStream.CreateInstance(data);
			this.MergeFrom(codedInputStream);
			codedInputStream.CheckLastTagWas(0U);
			return this.ThisBuilder;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002178 File Offset: 0x00000378
		public TBuilder MergeFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			CodedInputStream codedInputStream = CodedInputStream.CreateInstance(data);
			this.MergeFrom(codedInputStream, extensionRegistry);
			codedInputStream.CheckLastTagWas(0U);
			return this.ThisBuilder;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000021A4 File Offset: 0x000003A4
		public TBuilder MergeFrom(Stream input)
		{
			CodedInputStream codedInputStream = CodedInputStream.CreateInstance(input);
			this.MergeFrom(codedInputStream);
			codedInputStream.CheckLastTagWas(0U);
			return this.ThisBuilder;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000021D0 File Offset: 0x000003D0
		public TBuilder MergeFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			CodedInputStream codedInputStream = CodedInputStream.CreateInstance(input);
			this.MergeFrom(codedInputStream, extensionRegistry);
			codedInputStream.CheckLastTagWas(0U);
			return this.ThisBuilder;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000021FA File Offset: 0x000003FA
		IBuilderLite IBuilderLite.WeakClear()
		{
			return this.Clear();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002207 File Offset: 0x00000407
		IBuilderLite IBuilderLite.WeakMergeFrom(IMessageLite message)
		{
			return this.MergeFrom(message);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002215 File Offset: 0x00000415
		IBuilderLite IBuilderLite.WeakMergeFrom(ByteString data)
		{
			return this.MergeFrom(data);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002223 File Offset: 0x00000423
		IBuilderLite IBuilderLite.WeakMergeFrom(ByteString data, ExtensionRegistry registry)
		{
			return this.MergeFrom(data, registry);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002232 File Offset: 0x00000432
		IBuilderLite IBuilderLite.WeakMergeFrom(ICodedInputStream input)
		{
			return this.MergeFrom(input);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002240 File Offset: 0x00000440
		IBuilderLite IBuilderLite.WeakMergeFrom(ICodedInputStream input, ExtensionRegistry registry)
		{
			return this.MergeFrom(input, registry);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000224F File Offset: 0x0000044F
		IMessageLite IBuilderLite.WeakBuild()
		{
			return this.Build();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000225C File Offset: 0x0000045C
		IMessageLite IBuilderLite.WeakBuildPartial()
		{
			return this.BuildPartial();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002269 File Offset: 0x00000469
		IBuilderLite IBuilderLite.WeakClone()
		{
			return this.Clone();
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002276 File Offset: 0x00000476
		IMessageLite IBuilderLite.WeakDefaultInstanceForType
		{
			get
			{
				return this.DefaultInstanceForType;
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002284 File Offset: 0x00000484
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(AbstractBuilderLite<TMessage, TBuilder>.SerializationSurrogate));
			string name = "message";
			TBuilder tbuilder = this.Clone();
			TMessage tmessage = tbuilder.BuildPartial();
			info.AddValue(name, tmessage.ToByteArray());
		}

		// Token: 0x02000005 RID: 5
		private class LimitedInputStream : Stream
		{
			// Token: 0x0600003A RID: 58 RVA: 0x000022D6 File Offset: 0x000004D6
			internal LimitedInputStream(Stream proxied, int size)
			{
				this.proxied = proxied;
				this.bytesLeft = size;
			}

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x0600003B RID: 59 RVA: 0x000022EC File Offset: 0x000004EC
			public override bool CanRead
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000009 RID: 9
			// (get) Token: 0x0600003C RID: 60 RVA: 0x000022EF File Offset: 0x000004EF
			public override bool CanSeek
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x0600003D RID: 61 RVA: 0x000022F2 File Offset: 0x000004F2
			public override bool CanWrite
			{
				get
				{
					return false;
				}
			}

			// Token: 0x0600003E RID: 62 RVA: 0x000022F5 File Offset: 0x000004F5
			public override void Flush()
			{
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x0600003F RID: 63 RVA: 0x000022F7 File Offset: 0x000004F7
			public override long Length
			{
				get
				{
					throw new NotSupportedException();
				}
			}

			// Token: 0x1700000C RID: 12
			// (get) Token: 0x06000040 RID: 64 RVA: 0x000022FE File Offset: 0x000004FE
			// (set) Token: 0x06000041 RID: 65 RVA: 0x00002305 File Offset: 0x00000505
			public override long Position
			{
				get
				{
					throw new NotSupportedException();
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			// Token: 0x06000042 RID: 66 RVA: 0x0000230C File Offset: 0x0000050C
			public override int Read(byte[] buffer, int offset, int count)
			{
				if (this.bytesLeft > 0)
				{
					int num = this.proxied.Read(buffer, offset, Math.Min(this.bytesLeft, count));
					this.bytesLeft -= num;
					return num;
				}
				return 0;
			}

			// Token: 0x06000043 RID: 67 RVA: 0x0000234D File Offset: 0x0000054D
			public override long Seek(long offset, SeekOrigin origin)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000044 RID: 68 RVA: 0x00002354 File Offset: 0x00000554
			public override void SetLength(long value)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000045 RID: 69 RVA: 0x0000235B File Offset: 0x0000055B
			public override void Write(byte[] buffer, int offset, int count)
			{
				throw new NotSupportedException();
			}

			// Token: 0x04000001 RID: 1
			private readonly Stream proxied;

			// Token: 0x04000002 RID: 2
			private int bytesLeft;
		}

		// Token: 0x02000006 RID: 6
		[Serializable]
		private sealed class SerializationSurrogate : IObjectReference, ISerializable
		{
			// Token: 0x06000046 RID: 70 RVA: 0x00002362 File Offset: 0x00000562
			private SerializationSurrogate(SerializationInfo info, StreamingContext context)
			{
				this._message = (byte[])info.GetValue("message", typeof(byte[]));
			}

			// Token: 0x06000047 RID: 71 RVA: 0x0000238C File Offset: 0x0000058C
			object IObjectReference.GetRealObject(StreamingContext context)
			{
				ExtensionRegistry extensionRegistry = context.Context as ExtensionRegistry;
				TBuilder templateInstance = AbstractBuilderLite<TMessage, TBuilder>.SerializationSurrogate.TemplateInstance;
				TMessage defaultInstanceForType = templateInstance.DefaultInstanceForType;
				TBuilder tbuilder = defaultInstanceForType.CreateBuilderForType();
				tbuilder.MergeFrom(this._message, extensionRegistry ?? ExtensionRegistry.Empty);
				IDeserializationCallback deserializationCallback = tbuilder as IDeserializationCallback;
				if (deserializationCallback != null)
				{
					deserializationCallback.OnDeserialization(context);
				}
				return tbuilder;
			}

			// Token: 0x06000048 RID: 72 RVA: 0x00002408 File Offset: 0x00000608
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
				info.AddValue("message", this._message);
			}

			// Token: 0x04000003 RID: 3
			private static readonly TBuilder TemplateInstance = (TBuilder)((object)Activator.CreateInstance(typeof(TBuilder)));

			// Token: 0x04000004 RID: 4
			private readonly byte[] _message;
		}
	}
}
