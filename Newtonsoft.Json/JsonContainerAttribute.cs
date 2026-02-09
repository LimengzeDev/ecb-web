using System;

namespace Newtonsoft.Json
{
	// Token: 0x02000025 RID: 37
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
	public abstract class JsonContainerAttribute : Attribute
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00006F1E File Offset: 0x0000511E
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00006F26 File Offset: 0x00005126
		public string Id { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00006F2F File Offset: 0x0000512F
		// (set) Token: 0x06000170 RID: 368 RVA: 0x00006F37 File Offset: 0x00005137
		public string Title { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00006F40 File Offset: 0x00005140
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00006F48 File Offset: 0x00005148
		public string Description { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00006F51 File Offset: 0x00005151
		// (set) Token: 0x06000174 RID: 372 RVA: 0x00006F59 File Offset: 0x00005159
		public Type ItemConverterType { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000175 RID: 373 RVA: 0x00006F64 File Offset: 0x00005164
		// (set) Token: 0x06000176 RID: 374 RVA: 0x00006F8A File Offset: 0x0000518A
		public bool IsReference
		{
			get
			{
				return this._isReference ?? false;
			}
			set
			{
				this._isReference = new bool?(value);
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00006F98 File Offset: 0x00005198
		// (set) Token: 0x06000178 RID: 376 RVA: 0x00006FBE File Offset: 0x000051BE
		public bool ItemIsReference
		{
			get
			{
				return this._itemIsReference ?? false;
			}
			set
			{
				this._itemIsReference = new bool?(value);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00006FCC File Offset: 0x000051CC
		// (set) Token: 0x0600017A RID: 378 RVA: 0x00006FF2 File Offset: 0x000051F2
		public ReferenceLoopHandling ItemReferenceLoopHandling
		{
			get
			{
				ReferenceLoopHandling? itemReferenceLoopHandling = this._itemReferenceLoopHandling;
				if (itemReferenceLoopHandling == null)
				{
					return ReferenceLoopHandling.Error;
				}
				return itemReferenceLoopHandling.GetValueOrDefault();
			}
			set
			{
				this._itemReferenceLoopHandling = new ReferenceLoopHandling?(value);
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00007000 File Offset: 0x00005200
		// (set) Token: 0x0600017C RID: 380 RVA: 0x00007026 File Offset: 0x00005226
		public TypeNameHandling ItemTypeNameHandling
		{
			get
			{
				TypeNameHandling? itemTypeNameHandling = this._itemTypeNameHandling;
				if (itemTypeNameHandling == null)
				{
					return TypeNameHandling.None;
				}
				return itemTypeNameHandling.GetValueOrDefault();
			}
			set
			{
				this._itemTypeNameHandling = new TypeNameHandling?(value);
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00007034 File Offset: 0x00005234
		protected JsonContainerAttribute()
		{
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000703C File Offset: 0x0000523C
		protected JsonContainerAttribute(string id)
		{
			this.Id = id;
		}

		// Token: 0x04000089 RID: 137
		internal bool? _isReference;

		// Token: 0x0400008A RID: 138
		internal bool? _itemIsReference;

		// Token: 0x0400008B RID: 139
		internal ReferenceLoopHandling? _itemReferenceLoopHandling;

		// Token: 0x0400008C RID: 140
		internal TypeNameHandling? _itemTypeNameHandling;
	}
}
