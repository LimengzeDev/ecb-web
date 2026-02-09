using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x020001C6 RID: 454
	public sealed class DesignSurfaceCollection : ICollection, IEnumerable
	{
		// Token: 0x060010E8 RID: 4328 RVA: 0x0005E5FC File Offset: 0x0005C7FC
		internal DesignSurfaceCollection(DesignerCollection designers)
		{
			this._designers = designers;
			if (this._designers == null)
			{
				this._designers = new DesignerCollection(null);
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x0005E61F File Offset: 0x0005C81F
		public int Count
		{
			get
			{
				return this._designers.Count;
			}
		}

		// Token: 0x170003E2 RID: 994
		public DesignSurface this[int index]
		{
			get
			{
				IDesignerHost designerHost = this._designers[index];
				DesignSurface designSurface = designerHost.GetService(typeof(DesignSurface)) as DesignSurface;
				if (designSurface == null)
				{
					throw new NotSupportedException();
				}
				return designSurface;
			}
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x0005E666 File Offset: 0x0005C866
		public IEnumerator GetEnumerator()
		{
			return new DesignSurfaceCollection.DesignSurfaceEnumerator(this._designers.GetEnumerator());
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x060010EC RID: 4332 RVA: 0x0005E678 File Offset: 0x0005C878
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x00004443 File Offset: 0x00002643
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x00003598 File Offset: 0x00001798
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x0005E680 File Offset: 0x0005C880
		void ICollection.CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				DesignSurface value = (DesignSurface)obj;
				array.SetValue(value, index++);
			}
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x0005E6DC File Offset: 0x0005C8DC
		public void CopyTo(DesignSurface[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x0005E6E6 File Offset: 0x0005C8E6
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040009A2 RID: 2466
		private DesignerCollection _designers;

		// Token: 0x0200049C RID: 1180
		private class DesignSurfaceEnumerator : IEnumerator
		{
			// Token: 0x06002B76 RID: 11126 RVA: 0x001039F8 File Offset: 0x00101BF8
			internal DesignSurfaceEnumerator(IEnumerator designerEnumerator)
			{
				this._designerEnumerator = designerEnumerator;
			}

			// Token: 0x17000929 RID: 2345
			// (get) Token: 0x06002B77 RID: 11127 RVA: 0x00103A08 File Offset: 0x00101C08
			public object Current
			{
				get
				{
					IDesignerHost designerHost = (IDesignerHost)this._designerEnumerator.Current;
					DesignSurface designSurface = designerHost.GetService(typeof(DesignSurface)) as DesignSurface;
					if (designSurface == null)
					{
						throw new NotSupportedException();
					}
					return designSurface;
				}
			}

			// Token: 0x06002B78 RID: 11128 RVA: 0x00103A46 File Offset: 0x00101C46
			public bool MoveNext()
			{
				return this._designerEnumerator.MoveNext();
			}

			// Token: 0x06002B79 RID: 11129 RVA: 0x00103A53 File Offset: 0x00101C53
			public void Reset()
			{
				this._designerEnumerator.Reset();
			}

			// Token: 0x04001E27 RID: 7719
			private IEnumerator _designerEnumerator;
		}
	}
}
