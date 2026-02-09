using System;
using System.Collections.Generic;
using Google.ProtocolBuffers.Collections;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x0200007A RID: 122
	internal static class DescriptorUtil
	{
		// Token: 0x06000A38 RID: 2616 RVA: 0x00017958 File Offset: 0x00015B58
		internal static IList<TOutput> ConvertAndMakeReadOnly<TInput, TOutput>(IList<TInput> input, DescriptorUtil.IndexedConverter<TInput, TOutput> converter)
		{
			TOutput[] array = new TOutput[input.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = converter(input[i], i);
			}
			return Lists<TOutput>.AsReadOnly(array);
		}

		// Token: 0x0200007B RID: 123
		// (Invoke) Token: 0x06000A3A RID: 2618
		internal delegate TOutput IndexedConverter<TInput, TOutput>(TInput element, int index);
	}
}
