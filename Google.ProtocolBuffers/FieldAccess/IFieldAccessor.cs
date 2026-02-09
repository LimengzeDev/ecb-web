using System;

namespace Google.ProtocolBuffers.FieldAccess
{
	// Token: 0x02000095 RID: 149
	internal interface IFieldAccessor<TMessage, TBuilder> where TMessage : IMessage<TMessage, TBuilder> where TBuilder : IBuilder<TMessage, TBuilder>
	{
		// Token: 0x06000AF7 RID: 2807
		bool Has(TMessage message);

		// Token: 0x06000AF8 RID: 2808
		int GetRepeatedCount(TMessage message);

		// Token: 0x06000AF9 RID: 2809
		void Clear(TBuilder builder);

		// Token: 0x06000AFA RID: 2810
		IBuilder CreateBuilder();

		// Token: 0x06000AFB RID: 2811
		object GetValue(TMessage message);

		// Token: 0x06000AFC RID: 2812
		void SetValue(TBuilder builder, object value);

		// Token: 0x06000AFD RID: 2813
		object GetRepeatedValue(TMessage message, int index);

		// Token: 0x06000AFE RID: 2814
		void SetRepeated(TBuilder builder, int index, object value);

		// Token: 0x06000AFF RID: 2815
		void AddRepeated(TBuilder builder, object value);

		// Token: 0x06000B00 RID: 2816
		object GetRepeatedWrapper(TBuilder builder);
	}
}
