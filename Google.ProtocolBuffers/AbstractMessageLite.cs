using System;
using System.IO;
using System.Runtime.Serialization;

namespace Google.ProtocolBuffers
{
	// Token: 0x0200000D RID: 13
	[Serializable]
	public abstract class AbstractMessageLite<TMessage, TBuilder> : IMessageLite<TMessage, TBuilder>, IMessageLite<TMessage>, IMessageLite, ISerializable where TMessage : AbstractMessageLite<TMessage, TBuilder> where TBuilder : AbstractBuilderLite<TMessage, TBuilder>
	{
		// Token: 0x060000AC RID: 172
		public abstract TBuilder CreateBuilderForType();

		// Token: 0x060000AD RID: 173
		public abstract TBuilder ToBuilder();

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000AE RID: 174
		public abstract TMessage DefaultInstanceForType { get; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000AF RID: 175
		public abstract bool IsInitialized { get; }

		// Token: 0x060000B0 RID: 176
		public abstract void WriteTo(ICodedOutputStream output);

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000B1 RID: 177
		public abstract int SerializedSize { get; }

		// Token: 0x060000B2 RID: 178
		public abstract void PrintTo(TextWriter writer);

		// Token: 0x060000B3 RID: 179 RVA: 0x00002744 File Offset: 0x00000944
		public ByteString ToByteString()
		{
			ByteString.CodedBuilder codedBuilder = new ByteString.CodedBuilder(this.SerializedSize);
			this.WriteTo(codedBuilder.CodedOutput);
			return codedBuilder.Build();
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00002770 File Offset: 0x00000970
		public byte[] ToByteArray()
		{
			byte[] array = new byte[this.SerializedSize];
			CodedOutputStream codedOutputStream = CodedOutputStream.CreateInstance(array);
			this.WriteTo(codedOutputStream);
			codedOutputStream.CheckNoSpaceLeft();
			return array;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000027A0 File Offset: 0x000009A0
		public void WriteTo(Stream output)
		{
			CodedOutputStream codedOutputStream = CodedOutputStream.CreateInstance(output);
			this.WriteTo(codedOutputStream);
			codedOutputStream.Flush();
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000027C4 File Offset: 0x000009C4
		public void WriteDelimitedTo(Stream output)
		{
			CodedOutputStream codedOutputStream = CodedOutputStream.CreateInstance(output);
			codedOutputStream.WriteRawVarint32((uint)this.SerializedSize);
			this.WriteTo(codedOutputStream);
			codedOutputStream.Flush();
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000027F1 File Offset: 0x000009F1
		IBuilderLite IMessageLite.WeakCreateBuilderForType()
		{
			return this.CreateBuilderForType();
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000027FE File Offset: 0x000009FE
		IBuilderLite IMessageLite.WeakToBuilder()
		{
			return this.ToBuilder();
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x0000280B File Offset: 0x00000A0B
		IMessageLite IMessageLite.WeakDefaultInstanceForType
		{
			get
			{
				return this.DefaultInstanceForType;
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00002818 File Offset: 0x00000A18
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(AbstractMessageLite<TMessage, TBuilder>.SerializationSurrogate));
			info.AddValue("message", this.ToByteArray());
			info.AddValue("initialized", this.IsInitialized);
		}

		// Token: 0x0200000E RID: 14
		[Serializable]
		private sealed class SerializationSurrogate : IObjectReference, ISerializable
		{
			// Token: 0x060000BC RID: 188 RVA: 0x00002854 File Offset: 0x00000A54
			private SerializationSurrogate(SerializationInfo info, StreamingContext context)
			{
				this._message = (byte[])info.GetValue("message", typeof(byte[]));
				this._initialized = info.GetBoolean("initialized");
			}

			// Token: 0x060000BD RID: 189 RVA: 0x00002890 File Offset: 0x00000A90
			object IObjectReference.GetRealObject(StreamingContext context)
			{
				ExtensionRegistry extensionRegistry = context.Context as ExtensionRegistry;
				TBuilder templateInstance = AbstractMessageLite<TMessage, TBuilder>.SerializationSurrogate.TemplateInstance;
				TMessage defaultInstanceForType = templateInstance.DefaultInstanceForType;
				TBuilder tbuilder = defaultInstanceForType.CreateBuilderForType();
				tbuilder.MergeFrom(this._message, extensionRegistry ?? ExtensionRegistry.Empty);
				IDeserializationCallback deserializationCallback = tbuilder as IDeserializationCallback;
				if (deserializationCallback != null)
				{
					deserializationCallback.OnDeserialization(context);
				}
				TMessage tmessage = this._initialized ? tbuilder.Build() : tbuilder.BuildPartial();
				deserializationCallback = (tmessage as IDeserializationCallback);
				if (deserializationCallback != null)
				{
					deserializationCallback.OnDeserialization(context);
				}
				return tmessage;
			}

			// Token: 0x060000BE RID: 190 RVA: 0x0000294D File Offset: 0x00000B4D
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
				info.AddValue("message", this._message);
			}

			// Token: 0x04000005 RID: 5
			private static readonly TBuilder TemplateInstance = (TBuilder)((object)Activator.CreateInstance(typeof(TBuilder)));

			// Token: 0x04000006 RID: 6
			private readonly byte[] _message;

			// Token: 0x04000007 RID: 7
			private readonly bool _initialized;
		}
	}
}
