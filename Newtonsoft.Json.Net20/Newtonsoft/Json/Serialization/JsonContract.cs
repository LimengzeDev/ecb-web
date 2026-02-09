using System;
using System.Reflection;
using System.Runtime.Serialization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000053 RID: 83
	public abstract class JsonContract
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x00010F70 File Offset: 0x0000F170
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x00010F78 File Offset: 0x0000F178
		public Type UnderlyingType { get; private set; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00010F84 File Offset: 0x0000F184
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x00010F8C File Offset: 0x0000F18C
		public Type CreatedType { get; set; }

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x00010F98 File Offset: 0x0000F198
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x00010FA0 File Offset: 0x0000F1A0
		public bool? IsReference { get; set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x00010FAC File Offset: 0x0000F1AC
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x00010FB4 File Offset: 0x0000F1B4
		public JsonConverter Converter { get; set; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x00010FC0 File Offset: 0x0000F1C0
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x00010FC8 File Offset: 0x0000F1C8
		public MethodInfo OnDeserialized { get; set; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x00010FD4 File Offset: 0x0000F1D4
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x00010FDC File Offset: 0x0000F1DC
		public MethodInfo OnDeserializing { get; set; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x00010FE8 File Offset: 0x0000F1E8
		// (set) Token: 0x0600044B RID: 1099 RVA: 0x00010FF0 File Offset: 0x0000F1F0
		public MethodInfo OnSerialized { get; set; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x00010FFC File Offset: 0x0000F1FC
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x00011004 File Offset: 0x0000F204
		public MethodInfo OnSerializing { get; set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x00011010 File Offset: 0x0000F210
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x00011018 File Offset: 0x0000F218
		public System.Func<object> DefaultCreator { get; set; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x00011024 File Offset: 0x0000F224
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x0001102C File Offset: 0x0000F22C
		public bool DefaultCreatorNonPublic { get; set; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x00011038 File Offset: 0x0000F238
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x00011040 File Offset: 0x0000F240
		public MethodInfo OnError { get; set; }

		// Token: 0x06000454 RID: 1108 RVA: 0x0001104C File Offset: 0x0000F24C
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

		// Token: 0x06000455 RID: 1109 RVA: 0x0001108C File Offset: 0x0000F28C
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

		// Token: 0x06000456 RID: 1110 RVA: 0x000110CC File Offset: 0x0000F2CC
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

		// Token: 0x06000457 RID: 1111 RVA: 0x0001110C File Offset: 0x0000F30C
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

		// Token: 0x06000458 RID: 1112 RVA: 0x0001114C File Offset: 0x0000F34C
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

		// Token: 0x06000459 RID: 1113 RVA: 0x00011194 File Offset: 0x0000F394
		internal JsonContract(Type underlyingType)
		{
			ValidationUtils.ArgumentNotNull(underlyingType, "underlyingType");
			this.UnderlyingType = underlyingType;
		}
	}
}
