using System;
using System.Collections;
using System.Globalization;
using System.Threading;
using System.Web.Caching;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000810 RID: 2064
	internal abstract class BuildResult
	{
		// Token: 0x060062EF RID: 25327 RVA: 0x0015B340 File Offset: 0x00159540
		internal static BuildResult CreateBuildResultFromCode(BuildResultTypeCode code, VirtualPath virtualPath)
		{
			BuildResult buildResult;
			switch (code)
			{
			case BuildResultTypeCode.BuildResultCompiledAssembly:
				buildResult = new BuildResultCompiledAssembly();
				goto IL_72;
			case BuildResultTypeCode.BuildResultCompiledType:
				buildResult = new BuildResultCompiledType();
				goto IL_72;
			case BuildResultTypeCode.BuildResultCompiledTemplateType:
				buildResult = new BuildResultCompiledTemplateType();
				goto IL_72;
			case BuildResultTypeCode.BuildResultCustomString:
				buildResult = new BuildResultCustomString();
				goto IL_72;
			case BuildResultTypeCode.BuildResultMainCodeAssembly:
				buildResult = new BuildResultMainCodeAssembly();
				goto IL_72;
			case BuildResultTypeCode.BuildResultCodeCompileUnit:
				buildResult = new BuildResultCodeCompileUnit();
				goto IL_72;
			case BuildResultTypeCode.BuildResultCompiledGlobalAsaxType:
				buildResult = new BuildResultCompiledGlobalAsaxType();
				goto IL_72;
			case BuildResultTypeCode.BuildResultResourceAssembly:
				buildResult = new BuildResultResourceAssembly();
				goto IL_72;
			}
			return null;
			IL_72:
			buildResult.VirtualPath = virtualPath;
			buildResult._nextUpToDateCheck = DateTime.MinValue;
			return buildResult;
		}

		// Token: 0x060062F0 RID: 25328 RVA: 0x0015B3D2 File Offset: 0x001595D2
		internal virtual BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.Invalid;
		}

		// Token: 0x17001BFE RID: 7166
		// (get) Token: 0x060062F1 RID: 25329 RVA: 0x0015B3D5 File Offset: 0x001595D5
		// (set) Token: 0x060062F2 RID: 25330 RVA: 0x0015B3E2 File Offset: 0x001595E2
		internal int Flags
		{
			get
			{
				return this._flags.IntegerValue;
			}
			set
			{
				this._flags.IntegerValue = value;
			}
		}

		// Token: 0x17001BFF RID: 7167
		// (get) Token: 0x060062F3 RID: 25331 RVA: 0x0015B3F0 File Offset: 0x001595F0
		// (set) Token: 0x060062F4 RID: 25332 RVA: 0x0015B3F8 File Offset: 0x001595F8
		internal VirtualPath VirtualPath
		{
			get
			{
				return this._virtualPath;
			}
			set
			{
				this._virtualPath = value;
			}
		}

		// Token: 0x17001C00 RID: 7168
		// (get) Token: 0x060062F5 RID: 25333 RVA: 0x0015B401 File Offset: 0x00159601
		// (set) Token: 0x060062F6 RID: 25334 RVA: 0x0015B413 File Offset: 0x00159613
		internal bool UsesCacheDependency
		{
			get
			{
				return this._flags[65536];
			}
			set
			{
				this._flags[65536] = value;
			}
		}

		// Token: 0x17001C01 RID: 7169
		// (get) Token: 0x060062F7 RID: 25335 RVA: 0x0015B426 File Offset: 0x00159626
		internal bool ShutdownAppDomainOnChange
		{
			get
			{
				return this._flags[1];
			}
		}

		// Token: 0x17001C02 RID: 7170
		// (get) Token: 0x060062F8 RID: 25336 RVA: 0x0015B434 File Offset: 0x00159634
		internal ICollection VirtualPathDependencies
		{
			get
			{
				return this._virtualPathDependencies;
			}
		}

		// Token: 0x17001C03 RID: 7171
		// (get) Token: 0x060062F9 RID: 25337 RVA: 0x0015B43C File Offset: 0x0015963C
		// (set) Token: 0x060062FA RID: 25338 RVA: 0x0015B44A File Offset: 0x0015964A
		internal string VirtualPathDependenciesHash
		{
			get
			{
				this.EnsureVirtualPathDependenciesHashComputed();
				return this._virtualPathDependenciesHash;
			}
			set
			{
				this._virtualPathDependenciesHash = value;
			}
		}

		// Token: 0x17001C04 RID: 7172
		// (get) Token: 0x060062FB RID: 25339 RVA: 0x0015B453 File Offset: 0x00159653
		internal bool DependenciesHashComputed
		{
			get
			{
				return this._flags[1048576];
			}
		}

		// Token: 0x060062FC RID: 25340 RVA: 0x0015B465 File Offset: 0x00159665
		internal void EnsureVirtualPathDependenciesHashComputed()
		{
			if (!this.DependenciesHashComputed)
			{
				if (this._virtualPathDependencies != null)
				{
					this._virtualPathDependencies.Sort(InvariantComparer.Default);
				}
				this._virtualPathDependenciesHash = this.ComputeSourceDependenciesHashCode(null);
				this._flags[1048576] = true;
			}
		}

		// Token: 0x060062FD RID: 25341 RVA: 0x0015B4A5 File Offset: 0x001596A5
		internal void SetVirtualPathDependencies(ArrayList sourceDependencies)
		{
			this._virtualPathDependencies = sourceDependencies;
		}

		// Token: 0x060062FE RID: 25342 RVA: 0x0015B4AE File Offset: 0x001596AE
		internal void AddVirtualPathDependencies(ICollection sourceDependencies)
		{
			if (sourceDependencies == null)
			{
				return;
			}
			if (this._virtualPathDependencies == null)
			{
				this._virtualPathDependencies = new ArrayList(sourceDependencies);
				return;
			}
			this._virtualPathDependencies.AddRange(sourceDependencies);
		}

		// Token: 0x17001C05 RID: 7173
		// (get) Token: 0x060062FF RID: 25343 RVA: 0x000098C3 File Offset: 0x00007AC3
		internal virtual bool IsUnloadable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001C06 RID: 7174
		// (get) Token: 0x06006300 RID: 25344 RVA: 0x000098C3 File Offset: 0x00007AC3
		internal virtual bool CacheToDisk
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001C07 RID: 7175
		// (get) Token: 0x06006301 RID: 25345 RVA: 0x0015B4D5 File Offset: 0x001596D5
		// (set) Token: 0x06006302 RID: 25346 RVA: 0x0015B4EA File Offset: 0x001596EA
		internal bool CacheToMemory
		{
			get
			{
				return !this._flags[262144];
			}
			set
			{
				this._flags[262144] = !value;
			}
		}

		// Token: 0x17001C08 RID: 7176
		// (get) Token: 0x06006303 RID: 25347 RVA: 0x0015B500 File Offset: 0x00159700
		internal virtual DateTime MemoryCacheExpiration
		{
			get
			{
				return Cache.NoAbsoluteExpiration;
			}
		}

		// Token: 0x17001C09 RID: 7177
		// (get) Token: 0x06006304 RID: 25348 RVA: 0x0015B507 File Offset: 0x00159707
		internal virtual TimeSpan MemoryCacheSlidingExpiration
		{
			get
			{
				return Cache.NoSlidingExpiration;
			}
		}

		// Token: 0x06006305 RID: 25349 RVA: 0x0015B510 File Offset: 0x00159710
		protected void ReadPreservedFlags(PreservationFileReader pfr)
		{
			string attribute = pfr.GetAttribute("flags");
			if (attribute != null && attribute.Length != 0)
			{
				this.Flags = int.Parse(attribute, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x06006306 RID: 25350 RVA: 0x0015B54A File Offset: 0x0015974A
		internal virtual void GetPreservedAttributes(PreservationFileReader pfr)
		{
			this.ReadPreservedFlags(pfr);
		}

		// Token: 0x06006307 RID: 25351 RVA: 0x0015B554 File Offset: 0x00159754
		internal virtual void SetPreservedAttributes(PreservationFileWriter pfw)
		{
			if (this.Flags != 0)
			{
				pfw.SetAttribute("flags", this.Flags.ToString("x", CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x06006308 RID: 25352 RVA: 0x00003A85 File Offset: 0x00001C85
		internal virtual void RemoveOutOfDateResources(PreservationFileReader pfw)
		{
		}

		// Token: 0x06006309 RID: 25353 RVA: 0x0015B58C File Offset: 0x0015978C
		internal long ComputeHashCode(long hashCode)
		{
			return this.ComputeHashCode(hashCode, 0L);
		}

		// Token: 0x0600630A RID: 25354 RVA: 0x0015B598 File Offset: 0x00159798
		internal long ComputeHashCode(long hashCode1, long hashCode2)
		{
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			if (hashCode1 != 0L)
			{
				hashCodeCombiner.AddObject(hashCode1);
			}
			if (hashCode2 != 0L)
			{
				hashCodeCombiner.AddObject(hashCode2);
			}
			this.ComputeHashCode(hashCodeCombiner);
			return hashCodeCombiner.CombinedHash;
		}

		// Token: 0x0600630B RID: 25355 RVA: 0x00003A85 File Offset: 0x00001C85
		protected virtual void ComputeHashCode(HashCodeCombiner hashCodeCombiner)
		{
		}

		// Token: 0x0600630C RID: 25356 RVA: 0x0015B5CC File Offset: 0x001597CC
		internal virtual string ComputeSourceDependenciesHashCode(VirtualPath virtualPath)
		{
			if (this.VirtualPathDependencies == null)
			{
				return string.Empty;
			}
			if (virtualPath == null)
			{
				virtualPath = this.VirtualPath;
			}
			return virtualPath.GetFileHash(this.VirtualPathDependencies);
		}

		// Token: 0x0600630D RID: 25357 RVA: 0x0015B5FC File Offset: 0x001597FC
		internal bool IsUpToDate(VirtualPath virtualPath, bool ensureIsUpToDate)
		{
			if (!ensureIsUpToDate)
			{
				return true;
			}
			if (this._lock < 0)
			{
				return false;
			}
			DateTime now = DateTime.Now;
			if (now < this._nextUpToDateCheck && !BuildManagerHost.InClientBuildManager)
			{
				return true;
			}
			if (Interlocked.CompareExchange(ref this._lock, 1, 0) != 0)
			{
				return true;
			}
			string text;
			try
			{
				text = this.ComputeSourceDependenciesHashCode(virtualPath);
			}
			catch
			{
				Interlocked.Exchange(ref this._lock, 0);
				throw;
			}
			if (text == null || text != this._virtualPathDependenciesHash)
			{
				this._lock = -1;
				return false;
			}
			this._nextUpToDateCheck = now.AddSeconds(2.0);
			Interlocked.Exchange(ref this._lock, 0);
			return true;
		}

		// Token: 0x04003360 RID: 13152
		protected const int usesCacheDependency = 65536;

		// Token: 0x04003361 RID: 13153
		protected const int usesExistingAssembly = 131072;

		// Token: 0x04003362 RID: 13154
		private const int noMemoryCache = 262144;

		// Token: 0x04003363 RID: 13155
		protected const int hasAppOrSessionObjects = 524288;

		// Token: 0x04003364 RID: 13156
		protected const int dependenciesHashComputed = 1048576;

		// Token: 0x04003365 RID: 13157
		protected SimpleBitVector32 _flags;

		// Token: 0x04003366 RID: 13158
		private VirtualPath _virtualPath;

		// Token: 0x04003367 RID: 13159
		private ArrayList _virtualPathDependencies;

		// Token: 0x04003368 RID: 13160
		private string _virtualPathDependenciesHash;

		// Token: 0x04003369 RID: 13161
		private DateTime _nextUpToDateCheck = DateTime.Now.AddSeconds(2.0);

		// Token: 0x0400336A RID: 13162
		private int _lock;

		// Token: 0x0400336B RID: 13163
		private const int UpdateInterval = 2;
	}
}
