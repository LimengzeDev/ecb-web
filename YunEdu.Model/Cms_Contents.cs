using System;

namespace YunEdu.Model
{
	// Token: 0x02000012 RID: 18
	[Serializable]
	public class Cms_Contents
	{
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00002F9E File Offset: 0x00001F9E
		// (set) Token: 0x060001CC RID: 460 RVA: 0x00002F95 File Offset: 0x00001F95
		public Guid ContentId
		{
			get
			{
				return this._contentid;
			}
			set
			{
				this._contentid = value;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00002FAF File Offset: 0x00001FAF
		// (set) Token: 0x060001CE RID: 462 RVA: 0x00002FA6 File Offset: 0x00001FA6
		public string ContentTitle
		{
			get
			{
				return this._contenttitle;
			}
			set
			{
				this._contenttitle = value;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x00002FC0 File Offset: 0x00001FC0
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x00002FB7 File Offset: 0x00001FB7
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00002FD1 File Offset: 0x00001FD1
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x00002FC8 File Offset: 0x00001FC8
		public DateTime ContentPostDate
		{
			get
			{
				return this._contentpostdate;
			}
			set
			{
				this._contentpostdate = value;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00002FE2 File Offset: 0x00001FE2
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x00002FD9 File Offset: 0x00001FD9
		public string ContentText
		{
			get
			{
				return this._contenttext;
			}
			set
			{
				this._contenttext = value;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x00002FF3 File Offset: 0x00001FF3
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x00002FEA File Offset: 0x00001FEA
		public string ContentFrom
		{
			get
			{
				return this._contentfrom;
			}
			set
			{
				this._contentfrom = value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x00003004 File Offset: 0x00002004
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x00002FFB File Offset: 0x00001FFB
		public int ColumnID
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060001DB RID: 475 RVA: 0x00003015 File Offset: 0x00002015
		// (set) Token: 0x060001DA RID: 474 RVA: 0x0000300C File Offset: 0x0000200C
		public bool IsPublished
		{
			get
			{
				return this._ispublished;
			}
			set
			{
				this._ispublished = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060001DD RID: 477 RVA: 0x00003026 File Offset: 0x00002026
		// (set) Token: 0x060001DC RID: 476 RVA: 0x0000301D File Offset: 0x0000201D
		public bool IsPrivate
		{
			get
			{
				return this._isprivate;
			}
			set
			{
				this._isprivate = value;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060001DF RID: 479 RVA: 0x00003037 File Offset: 0x00002037
		// (set) Token: 0x060001DE RID: 478 RVA: 0x0000302E File Offset: 0x0000202E
		public bool IsDeleted
		{
			get
			{
				return this._isdeleted;
			}
			set
			{
				this._isdeleted = value;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x00003048 File Offset: 0x00002048
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000303F File Offset: 0x0000203F
		public bool IsTop
		{
			get
			{
				return this._istop;
			}
			set
			{
				this._istop = value;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00003059 File Offset: 0x00002059
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x00003050 File Offset: 0x00002050
		public string ContentStyle
		{
			get
			{
				return this._contentstyle;
			}
			set
			{
				this._contentstyle = value;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000306A File Offset: 0x0000206A
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x00003061 File Offset: 0x00002061
		public string ContentType
		{
			get
			{
				return this._contenttype;
			}
			set
			{
				this._contenttype = value;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000307B File Offset: 0x0000207B
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x00003072 File Offset: 0x00002072
		public int ContentViews
		{
			get
			{
				return this._contentviews;
			}
			set
			{
				this._contentviews = value;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000308C File Offset: 0x0000208C
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x00003083 File Offset: 0x00002083
		public Guid ApplicationId
		{
			get
			{
				return this._applicationid;
			}
			set
			{
				this._applicationid = value;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000309D File Offset: 0x0000209D
		// (set) Token: 0x060001EA RID: 490 RVA: 0x00003094 File Offset: 0x00002094
		public bool IsElite
		{
			get
			{
				return this._iselite;
			}
			set
			{
				this._iselite = value;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060001ED RID: 493 RVA: 0x000030AE File Offset: 0x000020AE
		// (set) Token: 0x060001EC RID: 492 RVA: 0x000030A5 File Offset: 0x000020A5
		public bool IsPicture
		{
			get
			{
				return this._ispicture;
			}
			set
			{
				this._ispicture = value;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060001EF RID: 495 RVA: 0x000030BF File Offset: 0x000020BF
		// (set) Token: 0x060001EE RID: 494 RVA: 0x000030B6 File Offset: 0x000020B6
		public string PictureUrl
		{
			get
			{
				return this._pictureurl;
			}
			set
			{
				this._pictureurl = value;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x000030D0 File Offset: 0x000020D0
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x000030C7 File Offset: 0x000020C7
		public bool IsNews
		{
			get
			{
				return this._isnews;
			}
			set
			{
				this._isnews = value;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x000030E1 File Offset: 0x000020E1
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x000030D8 File Offset: 0x000020D8
		public bool IsLink
		{
			get
			{
				return this._islink;
			}
			set
			{
				this._islink = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x000030F2 File Offset: 0x000020F2
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x000030E9 File Offset: 0x000020E9
		public string Summary
		{
			get
			{
				return this._summary;
			}
			set
			{
				this._summary = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x00003103 File Offset: 0x00002103
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x000030FA File Offset: 0x000020FA
		public int ContentAgrees
		{
			get
			{
				return this._contentagrees;
			}
			set
			{
				this._contentagrees = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00003114 File Offset: 0x00002114
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x0000310B File Offset: 0x0000210B
		public int ContentAgainsts
		{
			get
			{
				return this._contentagainsts;
			}
			set
			{
				this._contentagainsts = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00003125 File Offset: 0x00002125
		// (set) Token: 0x060001FA RID: 506 RVA: 0x0000311C File Offset: 0x0000211C
		public int? ForumId
		{
			get
			{
				return this._forumid;
			}
			set
			{
				this._forumid = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00003136 File Offset: 0x00002136
		// (set) Token: 0x060001FC RID: 508 RVA: 0x0000312D File Offset: 0x0000212D
		public int? TopicId
		{
			get
			{
				return this._topicid;
			}
			set
			{
				this._topicid = value;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060001FF RID: 511 RVA: 0x00003147 File Offset: 0x00002147
		// (set) Token: 0x060001FE RID: 510 RVA: 0x0000313E File Offset: 0x0000213E
		public int? BaiduRank
		{
			get
			{
				return this._baidurank;
			}
			set
			{
				this._baidurank = value;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000201 RID: 513 RVA: 0x00003158 File Offset: 0x00002158
		// (set) Token: 0x06000200 RID: 512 RVA: 0x0000314F File Offset: 0x0000214F
		public int? GoogleRank
		{
			get
			{
				return this._googlerank;
			}
			set
			{
				this._googlerank = value;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000203 RID: 515 RVA: 0x00003169 File Offset: 0x00002169
		// (set) Token: 0x06000202 RID: 514 RVA: 0x00003160 File Offset: 0x00002160
		public string TagIds
		{
			get
			{
				return this._tagids;
			}
			set
			{
				this._tagids = value;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0000317A File Offset: 0x0000217A
		// (set) Token: 0x06000204 RID: 516 RVA: 0x00003171 File Offset: 0x00002171
		public int? ColorIndex
		{
			get
			{
				return this._colorindex;
			}
			set
			{
				this._colorindex = value;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000318B File Offset: 0x0000218B
		// (set) Token: 0x06000206 RID: 518 RVA: 0x00003182 File Offset: 0x00002182
		public bool IsComment
		{
			get
			{
				return this._iscomment;
			}
			set
			{
				this._iscomment = value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000319C File Offset: 0x0000219C
		// (set) Token: 0x06000208 RID: 520 RVA: 0x00003193 File Offset: 0x00002193
		public bool IsShowVote
		{
			get
			{
				return this._isshowvote;
			}
			set
			{
				this._isshowvote = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600020B RID: 523 RVA: 0x000031AD File Offset: 0x000021AD
		// (set) Token: 0x0600020A RID: 522 RVA: 0x000031A4 File Offset: 0x000021A4
		public bool IsFlexPaper
		{
			get
			{
				return this._isflexpaper;
			}
			set
			{
				this._isflexpaper = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600020D RID: 525 RVA: 0x000031BE File Offset: 0x000021BE
		// (set) Token: 0x0600020C RID: 524 RVA: 0x000031B5 File Offset: 0x000021B5
		public bool IsSource
		{
			get
			{
				return this._issource;
			}
			set
			{
				this._issource = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600020F RID: 527 RVA: 0x000031CF File Offset: 0x000021CF
		// (set) Token: 0x0600020E RID: 526 RVA: 0x000031C6 File Offset: 0x000021C6
		public DateTime contentUpdateDate
		{
			get
			{
				return this._contentupdatedate;
			}
			set
			{
				this._contentupdatedate = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000211 RID: 529 RVA: 0x000031E0 File Offset: 0x000021E0
		// (set) Token: 0x06000210 RID: 528 RVA: 0x000031D7 File Offset: 0x000021D7
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x040000DE RID: 222
		private Guid _contentid;

		// Token: 0x040000DF RID: 223
		private string _contenttitle;

		// Token: 0x040000E0 RID: 224
		private Guid _userid;

		// Token: 0x040000E1 RID: 225
		private DateTime _contentpostdate;

		// Token: 0x040000E2 RID: 226
		private string _contenttext;

		// Token: 0x040000E3 RID: 227
		private string _contentfrom;

		// Token: 0x040000E4 RID: 228
		private int _columnid;

		// Token: 0x040000E5 RID: 229
		private bool _ispublished;

		// Token: 0x040000E6 RID: 230
		private bool _isprivate;

		// Token: 0x040000E7 RID: 231
		private bool _isdeleted;

		// Token: 0x040000E8 RID: 232
		private bool _istop;

		// Token: 0x040000E9 RID: 233
		private string _contentstyle;

		// Token: 0x040000EA RID: 234
		private string _contenttype;

		// Token: 0x040000EB RID: 235
		private int _contentviews;

		// Token: 0x040000EC RID: 236
		private Guid _applicationid;

		// Token: 0x040000ED RID: 237
		private bool _iselite;

		// Token: 0x040000EE RID: 238
		private bool _ispicture;

		// Token: 0x040000EF RID: 239
		private string _pictureurl;

		// Token: 0x040000F0 RID: 240
		private bool _isnews;

		// Token: 0x040000F1 RID: 241
		private bool _islink;

		// Token: 0x040000F2 RID: 242
		private string _summary;

		// Token: 0x040000F3 RID: 243
		private int _contentagrees;

		// Token: 0x040000F4 RID: 244
		private int _contentagainsts;

		// Token: 0x040000F5 RID: 245
		private int? _forumid;

		// Token: 0x040000F6 RID: 246
		private int? _topicid;

		// Token: 0x040000F7 RID: 247
		private int? _baidurank;

		// Token: 0x040000F8 RID: 248
		private int? _googlerank;

		// Token: 0x040000F9 RID: 249
		private string _tagids;

		// Token: 0x040000FA RID: 250
		private int? _colorindex;

		// Token: 0x040000FB RID: 251
		private bool _iscomment;

		// Token: 0x040000FC RID: 252
		private bool _isshowvote;

		// Token: 0x040000FD RID: 253
		private bool _isflexpaper;

		// Token: 0x040000FE RID: 254
		private bool _issource;

		// Token: 0x040000FF RID: 255
		private DateTime _contentupdatedate;

		// Token: 0x04000100 RID: 256
		private string _columnpath;
	}
}
