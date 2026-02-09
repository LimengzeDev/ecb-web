using System;
using System.Collections;

namespace System.Deployment.Internal.Isolation
{
	// Token: 0x0200003E RID: 62
	internal sealed class EnumDefinitionIdentity : IEnumerator
	{
		// Token: 0x06000131 RID: 305 RVA: 0x00006E6E File Offset: 0x0000506E
		internal EnumDefinitionIdentity(IEnumDefinitionIdentity e)
		{
			if (e == null)
			{
				throw new ArgumentNullException();
			}
			this._enum = e;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00006E92 File Offset: 0x00005092
		private DefinitionIdentity GetCurrent()
		{
			if (this._current == null)
			{
				throw new InvalidOperationException();
			}
			return new DefinitionIdentity(this._current);
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00006EAD File Offset: 0x000050AD
		object IEnumerator.Current
		{
			get
			{
				return this.GetCurrent();
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00006EAD File Offset: 0x000050AD
		public DefinitionIdentity Current
		{
			get
			{
				return this.GetCurrent();
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000069ED File Offset: 0x00004BED
		public IEnumerator GetEnumerator()
		{
			return this;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00006EB5 File Offset: 0x000050B5
		public bool MoveNext()
		{
			if (this._enum.Next(1U, this._fetchList) == 1U)
			{
				this._current = this._fetchList[0];
				return true;
			}
			this._current = null;
			return false;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00006EE4 File Offset: 0x000050E4
		public void Reset()
		{
			this._current = null;
			this._enum.Reset();
		}

		// Token: 0x0400012E RID: 302
		private IEnumDefinitionIdentity _enum;

		// Token: 0x0400012F RID: 303
		private IDefinitionIdentity _current;

		// Token: 0x04000130 RID: 304
		private IDefinitionIdentity[] _fetchList = new IDefinitionIdentity[1];
	}
}
