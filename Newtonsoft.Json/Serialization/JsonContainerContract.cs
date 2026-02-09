using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000033 RID: 51
	public class JsonContainerContract : JsonContract
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x000079C6 File Offset: 0x00005BC6
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x000079CE File Offset: 0x00005BCE
		internal JsonContract ItemContract
		{
			get
			{
				return this._itemContract;
			}
			set
			{
				this._itemContract = value;
				if (this._itemContract != null)
				{
					this._finalItemContract = (this._itemContract.UnderlyingType.IsSealed() ? this._itemContract : null);
					return;
				}
				this._finalItemContract = null;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00007A08 File Offset: 0x00005C08
		internal JsonContract FinalItemContract
		{
			get
			{
				return this._finalItemContract;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00007A10 File Offset: 0x00005C10
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x00007A18 File Offset: 0x00005C18
		public JsonConverter ItemConverter { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00007A21 File Offset: 0x00005C21
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x00007A29 File Offset: 0x00005C29
		public bool? ItemIsReference { get; set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00007A32 File Offset: 0x00005C32
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00007A3A File Offset: 0x00005C3A
		public ReferenceLoopHandling? ItemReferenceLoopHandling { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00007A43 File Offset: 0x00005C43
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00007A4B File Offset: 0x00005C4B
		public TypeNameHandling? ItemTypeNameHandling { get; set; }

		// Token: 0x060001CE RID: 462 RVA: 0x00007A54 File Offset: 0x00005C54
		internal JsonContainerContract(Type underlyingType) : base(underlyingType)
		{
			JsonContainerAttribute jsonContainerAttribute = JsonTypeReflector.GetJsonContainerAttribute(underlyingType);
			if (jsonContainerAttribute != null)
			{
				if (jsonContainerAttribute.ItemConverterType != null)
				{
					this.ItemConverter = JsonConverterAttribute.CreateJsonConverterInstance(jsonContainerAttribute.ItemConverterType);
				}
				this.ItemIsReference = jsonContainerAttribute._itemIsReference;
				this.ItemReferenceLoopHandling = jsonContainerAttribute._itemReferenceLoopHandling;
				this.ItemTypeNameHandling = jsonContainerAttribute._itemTypeNameHandling;
			}
		}

		// Token: 0x040000BD RID: 189
		private JsonContract _itemContract;

		// Token: 0x040000BE RID: 190
		private JsonContract _finalItemContract;
	}
}
