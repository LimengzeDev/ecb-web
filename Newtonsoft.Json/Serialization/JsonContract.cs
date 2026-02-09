using System;
using System.Reflection;
using System.Runtime.Serialization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000032 RID: 50
	public abstract class JsonContract
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x0000769C File Offset: 0x0000589C
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x000076A4 File Offset: 0x000058A4
		public Type UnderlyingType { get; private set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x000076AD File Offset: 0x000058AD
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x000076B5 File Offset: 0x000058B5
		public Type CreatedType { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x000076BE File Offset: 0x000058BE
		// (set) Token: 0x060001AA RID: 426 RVA: 0x000076C6 File Offset: 0x000058C6
		public bool? IsReference { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001AB RID: 427 RVA: 0x000076CF File Offset: 0x000058CF
		// (set) Token: 0x060001AC RID: 428 RVA: 0x000076D7 File Offset: 0x000058D7
		public JsonConverter Converter { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001AD RID: 429 RVA: 0x000076E0 File Offset: 0x000058E0
		// (set) Token: 0x060001AE RID: 430 RVA: 0x000076E8 File Offset: 0x000058E8
		internal JsonConverter InternalConverter { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001AF RID: 431 RVA: 0x000076F1 File Offset: 0x000058F1
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x000076F9 File Offset: 0x000058F9
		public MethodInfo OnDeserialized { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00007702 File Offset: 0x00005902
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x0000770A File Offset: 0x0000590A
		public MethodInfo OnDeserializing { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00007713 File Offset: 0x00005913
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x0000771B File Offset: 0x0000591B
		public MethodInfo OnSerialized { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00007724 File Offset: 0x00005924
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x0000772C File Offset: 0x0000592C
		public MethodInfo OnSerializing { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00007735 File Offset: 0x00005935
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x0000773D File Offset: 0x0000593D
		public Func<object> DefaultCreator { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00007746 File Offset: 0x00005946
		// (set) Token: 0x060001BA RID: 442 RVA: 0x0000774E File Offset: 0x0000594E
		public bool DefaultCreatorNonPublic { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00007757 File Offset: 0x00005957
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000775F File Offset: 0x0000595F
		public MethodInfo OnError { get; set; }

		// Token: 0x060001BD RID: 445 RVA: 0x00007768 File Offset: 0x00005968
		internal void InvokeOnSerializing(object o, StreamingContext context)
		{
			if (this.OnSerializing != null)
			{
				this.OnSerializing.Invoke(o, new object[]
				{
					context
				});
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000077A4 File Offset: 0x000059A4
		internal void InvokeOnSerialized(object o, StreamingContext context)
		{
			if (this.OnSerialized != null)
			{
				this.OnSerialized.Invoke(o, new object[]
				{
					context
				});
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000077E0 File Offset: 0x000059E0
		internal void InvokeOnDeserializing(object o, StreamingContext context)
		{
			if (this.OnDeserializing != null)
			{
				this.OnDeserializing.Invoke(o, new object[]
				{
					context
				});
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000781C File Offset: 0x00005A1C
		internal void InvokeOnDeserialized(object o, StreamingContext context)
		{
			if (this.OnDeserialized != null)
			{
				this.OnDeserialized.Invoke(o, new object[]
				{
					context
				});
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00007858 File Offset: 0x00005A58
		internal void InvokeOnError(object o, StreamingContext context, ErrorContext errorContext)
		{
			if (this.OnError != null)
			{
				this.OnError.Invoke(o, new object[]
				{
					context,
					errorContext
				});
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00007898 File Offset: 0x00005A98
		internal JsonContract(Type underlyingType)
		{
			ValidationUtils.ArgumentNotNull(underlyingType, "underlyingType");
			this.UnderlyingType = underlyingType;
			this.IsNullable = ReflectionUtils.IsNullable(underlyingType);
			this.NonNullableUnderlyingType = ((this.IsNullable && ReflectionUtils.IsNullableType(underlyingType)) ? Nullable.GetUnderlyingType(underlyingType) : underlyingType);
			this.CreatedType = this.NonNullableUnderlyingType;
			this.IsConvertable = ConvertUtils.IsConvertible(this.NonNullableUnderlyingType);
			if (this.NonNullableUnderlyingType == typeof(byte[]))
			{
				this.InternalReadType = ReadType.ReadAsBytes;
				return;
			}
			if (this.NonNullableUnderlyingType == typeof(int))
			{
				this.InternalReadType = ReadType.ReadAsInt32;
				return;
			}
			if (this.NonNullableUnderlyingType == typeof(decimal))
			{
				this.InternalReadType = ReadType.ReadAsDecimal;
				return;
			}
			if (this.NonNullableUnderlyingType == typeof(string))
			{
				this.InternalReadType = ReadType.ReadAsString;
				return;
			}
			if (this.NonNullableUnderlyingType == typeof(DateTime))
			{
				this.InternalReadType = ReadType.ReadAsDateTime;
				return;
			}
			if (this.NonNullableUnderlyingType == typeof(DateTimeOffset))
			{
				this.InternalReadType = ReadType.ReadAsDateTimeOffset;
				return;
			}
			this.InternalReadType = ReadType.Read;
		}

		// Token: 0x040000AC RID: 172
		internal bool IsNullable;

		// Token: 0x040000AD RID: 173
		internal bool IsConvertable;

		// Token: 0x040000AE RID: 174
		internal Type NonNullableUnderlyingType;

		// Token: 0x040000AF RID: 175
		internal ReadType InternalReadType;

		// Token: 0x040000B0 RID: 176
		internal JsonContractType ContractType;
	}
}
