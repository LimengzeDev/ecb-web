using System;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000023 RID: 35
	[Serializable]
	public abstract class GeneratedBuilderLite<TMessage, TBuilder> : AbstractBuilderLite<TMessage, TBuilder> where TMessage : GeneratedMessageLite<TMessage, TBuilder> where TBuilder : GeneratedBuilderLite<TMessage, TBuilder>
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600022A RID: 554
		protected abstract TMessage MessageBeingBuilt { get; }

		// Token: 0x0600022B RID: 555 RVA: 0x000060E5 File Offset: 0x000042E5
		public override TBuilder MergeFrom(IMessageLite other)
		{
			return this.ThisBuilder;
		}

		// Token: 0x0600022C RID: 556
		public abstract TBuilder MergeFrom(TMessage other);

		// Token: 0x0600022D RID: 557 RVA: 0x000060ED File Offset: 0x000042ED
		[CLSCompliant(false)]
		protected virtual bool ParseUnknownField(ICodedInputStream input, ExtensionRegistry extensionRegistry, uint tag, string fieldName)
		{
			return input.SkipField();
		}

		// Token: 0x0600022E RID: 558 RVA: 0x000060F5 File Offset: 0x000042F5
		public TMessage BuildParsed()
		{
			if (!this.IsInitialized)
			{
				throw new UninitializedMessageException(this.MessageBeingBuilt).AsInvalidProtocolBufferException();
			}
			return this.BuildPartial();
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000611B File Offset: 0x0000431B
		public override TMessage Build()
		{
			if (!this.IsInitialized)
			{
				throw new UninitializedMessageException(this.MessageBeingBuilt);
			}
			return this.BuildPartial();
		}
	}
}
