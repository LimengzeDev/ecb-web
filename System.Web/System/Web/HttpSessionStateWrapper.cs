using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Web.SessionState;

namespace System.Web
{
	// Token: 0x02000035 RID: 53
	[TypeForwardedFrom("System.Web.Abstractions, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class HttpSessionStateWrapper : HttpSessionStateBase
	{
		// Token: 0x06000498 RID: 1176 RVA: 0x00005DA7 File Offset: 0x00003FA7
		public HttpSessionStateWrapper(HttpSessionState httpSessionState)
		{
			if (httpSessionState == null)
			{
				throw new ArgumentNullException("httpSessionState");
			}
			this._session = httpSessionState;
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x00005DC4 File Offset: 0x00003FC4
		// (set) Token: 0x0600049A RID: 1178 RVA: 0x00005DD1 File Offset: 0x00003FD1
		public override int CodePage
		{
			get
			{
				return this._session.CodePage;
			}
			set
			{
				this._session.CodePage = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x00004441 File Offset: 0x00002641
		public override HttpSessionStateBase Contents
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x00005DDF File Offset: 0x00003FDF
		public override HttpCookieMode CookieMode
		{
			get
			{
				return this._session.CookieMode;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x00005DEC File Offset: 0x00003FEC
		public override bool IsCookieless
		{
			get
			{
				return this._session.IsCookieless;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x00005DF9 File Offset: 0x00003FF9
		public override bool IsNewSession
		{
			get
			{
				return this._session.IsNewSession;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x00005E06 File Offset: 0x00004006
		public override bool IsReadOnly
		{
			get
			{
				return this._session.IsReadOnly;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x00005E13 File Offset: 0x00004013
		public override NameObjectCollectionBase.KeysCollection Keys
		{
			get
			{
				return this._session.Keys;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x00005E20 File Offset: 0x00004020
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x00005E2D File Offset: 0x0000402D
		public override int LCID
		{
			get
			{
				return this._session.LCID;
			}
			set
			{
				this._session.LCID = value;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x00005E3B File Offset: 0x0000403B
		public override SessionStateMode Mode
		{
			get
			{
				return this._session.Mode;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00005E48 File Offset: 0x00004048
		public override string SessionID
		{
			get
			{
				return this._session.SessionID;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00005E55 File Offset: 0x00004055
		public override HttpStaticObjectsCollectionBase StaticObjects
		{
			get
			{
				return new HttpStaticObjectsCollectionWrapper(this._session.StaticObjects);
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00005E67 File Offset: 0x00004067
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x00005E74 File Offset: 0x00004074
		public override int Timeout
		{
			get
			{
				return this._session.Timeout;
			}
			set
			{
				this._session.Timeout = value;
			}
		}

		// Token: 0x17000225 RID: 549
		public override object this[int index]
		{
			get
			{
				return this._session[index];
			}
			set
			{
				this._session[index] = value;
			}
		}

		// Token: 0x17000226 RID: 550
		public override object this[string name]
		{
			get
			{
				return this._session[name];
			}
			set
			{
				this._session[name] = value;
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00005EBC File Offset: 0x000040BC
		public override void Abandon()
		{
			this._session.Abandon();
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00005EC9 File Offset: 0x000040C9
		public override void Add(string name, object value)
		{
			this._session.Add(name, value);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00005ED8 File Offset: 0x000040D8
		public override void Clear()
		{
			this._session.Clear();
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00005EE5 File Offset: 0x000040E5
		public override void Remove(string name)
		{
			this._session.Remove(name);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00005EF3 File Offset: 0x000040F3
		public override void RemoveAll()
		{
			this._session.RemoveAll();
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00005F00 File Offset: 0x00004100
		public override void RemoveAt(int index)
		{
			this._session.RemoveAt(index);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00005F0E File Offset: 0x0000410E
		public override void CopyTo(Array array, int index)
		{
			this._session.CopyTo(array, index);
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00005F1D File Offset: 0x0000411D
		public override int Count
		{
			get
			{
				return this._session.Count;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x00005F2A File Offset: 0x0000412A
		public override bool IsSynchronized
		{
			get
			{
				return this._session.IsSynchronized;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x00005F37 File Offset: 0x00004137
		public override object SyncRoot
		{
			get
			{
				return this._session.SyncRoot;
			}
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00005F44 File Offset: 0x00004144
		public override IEnumerator GetEnumerator()
		{
			return this._session.GetEnumerator();
		}

		// Token: 0x04000110 RID: 272
		private readonly HttpSessionState _session;
	}
}
