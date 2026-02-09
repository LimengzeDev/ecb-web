using System;

namespace YunEdu.Model
{
	// Token: 0x02000077 RID: 119
	[Serializable]
	public class aspnet_Membership
	{
		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x00009181 File Offset: 0x00008181
		// (set) Token: 0x06000D51 RID: 3409 RVA: 0x00009178 File Offset: 0x00008178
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

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x00009192 File Offset: 0x00008192
		// (set) Token: 0x06000D53 RID: 3411 RVA: 0x00009189 File Offset: 0x00008189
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

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x000091A3 File Offset: 0x000081A3
		// (set) Token: 0x06000D55 RID: 3413 RVA: 0x0000919A File Offset: 0x0000819A
		public string Password
		{
			get
			{
				return this._password;
			}
			set
			{
				this._password = value;
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x000091B4 File Offset: 0x000081B4
		// (set) Token: 0x06000D57 RID: 3415 RVA: 0x000091AB File Offset: 0x000081AB
		public int PasswordFormat
		{
			get
			{
				return this._passwordformat;
			}
			set
			{
				this._passwordformat = value;
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06000D5A RID: 3418 RVA: 0x000091C5 File Offset: 0x000081C5
		// (set) Token: 0x06000D59 RID: 3417 RVA: 0x000091BC File Offset: 0x000081BC
		public string PasswordSalt
		{
			get
			{
				return this._passwordsalt;
			}
			set
			{
				this._passwordsalt = value;
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x000091D6 File Offset: 0x000081D6
		// (set) Token: 0x06000D5B RID: 3419 RVA: 0x000091CD File Offset: 0x000081CD
		public string MobilePIN
		{
			get
			{
				return this._mobilepin;
			}
			set
			{
				this._mobilepin = value;
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06000D5E RID: 3422 RVA: 0x000091E7 File Offset: 0x000081E7
		// (set) Token: 0x06000D5D RID: 3421 RVA: 0x000091DE File Offset: 0x000081DE
		public string Email
		{
			get
			{
				return this._email;
			}
			set
			{
				this._email = value;
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06000D60 RID: 3424 RVA: 0x000091F8 File Offset: 0x000081F8
		// (set) Token: 0x06000D5F RID: 3423 RVA: 0x000091EF File Offset: 0x000081EF
		public string LoweredEmail
		{
			get
			{
				return this._loweredemail;
			}
			set
			{
				this._loweredemail = value;
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06000D62 RID: 3426 RVA: 0x00009209 File Offset: 0x00008209
		// (set) Token: 0x06000D61 RID: 3425 RVA: 0x00009200 File Offset: 0x00008200
		public string PasswordQuestion
		{
			get
			{
				return this._passwordquestion;
			}
			set
			{
				this._passwordquestion = value;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06000D64 RID: 3428 RVA: 0x0000921A File Offset: 0x0000821A
		// (set) Token: 0x06000D63 RID: 3427 RVA: 0x00009211 File Offset: 0x00008211
		public string PasswordAnswer
		{
			get
			{
				return this._passwordanswer;
			}
			set
			{
				this._passwordanswer = value;
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06000D66 RID: 3430 RVA: 0x0000922B File Offset: 0x0000822B
		// (set) Token: 0x06000D65 RID: 3429 RVA: 0x00009222 File Offset: 0x00008222
		public bool IsApproved
		{
			get
			{
				return this._isapproved;
			}
			set
			{
				this._isapproved = value;
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06000D68 RID: 3432 RVA: 0x0000923C File Offset: 0x0000823C
		// (set) Token: 0x06000D67 RID: 3431 RVA: 0x00009233 File Offset: 0x00008233
		public bool IsLockedOut
		{
			get
			{
				return this._islockedout;
			}
			set
			{
				this._islockedout = value;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x0000924D File Offset: 0x0000824D
		// (set) Token: 0x06000D69 RID: 3433 RVA: 0x00009244 File Offset: 0x00008244
		public DateTime CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06000D6C RID: 3436 RVA: 0x0000925E File Offset: 0x0000825E
		// (set) Token: 0x06000D6B RID: 3435 RVA: 0x00009255 File Offset: 0x00008255
		public DateTime LastLoginDate
		{
			get
			{
				return this._lastlogindate;
			}
			set
			{
				this._lastlogindate = value;
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x0000926F File Offset: 0x0000826F
		// (set) Token: 0x06000D6D RID: 3437 RVA: 0x00009266 File Offset: 0x00008266
		public DateTime LastPasswordChangedDate
		{
			get
			{
				return this._lastpasswordchangeddate;
			}
			set
			{
				this._lastpasswordchangeddate = value;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x00009280 File Offset: 0x00008280
		// (set) Token: 0x06000D6F RID: 3439 RVA: 0x00009277 File Offset: 0x00008277
		public DateTime LastLockoutDate
		{
			get
			{
				return this._lastlockoutdate;
			}
			set
			{
				this._lastlockoutdate = value;
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x00009291 File Offset: 0x00008291
		// (set) Token: 0x06000D71 RID: 3441 RVA: 0x00009288 File Offset: 0x00008288
		public int FailedPasswordAttemptCount
		{
			get
			{
				return this._failedpasswordattemptcount;
			}
			set
			{
				this._failedpasswordattemptcount = value;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x000092A2 File Offset: 0x000082A2
		// (set) Token: 0x06000D73 RID: 3443 RVA: 0x00009299 File Offset: 0x00008299
		public DateTime FailedPasswordAttemptWindowStart
		{
			get
			{
				return this._failedpasswordattemptwindowstart;
			}
			set
			{
				this._failedpasswordattemptwindowstart = value;
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x000092B3 File Offset: 0x000082B3
		// (set) Token: 0x06000D75 RID: 3445 RVA: 0x000092AA File Offset: 0x000082AA
		public int FailedPasswordAnswerAttemptCount
		{
			get
			{
				return this._failedpasswordanswerattemptcount;
			}
			set
			{
				this._failedpasswordanswerattemptcount = value;
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x000092C4 File Offset: 0x000082C4
		// (set) Token: 0x06000D77 RID: 3447 RVA: 0x000092BB File Offset: 0x000082BB
		public DateTime FailedPasswordAnswerAttemptWindowStart
		{
			get
			{
				return this._failedpasswordanswerattemptwindowstart;
			}
			set
			{
				this._failedpasswordanswerattemptwindowstart = value;
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x000092D5 File Offset: 0x000082D5
		// (set) Token: 0x06000D79 RID: 3449 RVA: 0x000092CC File Offset: 0x000082CC
		public string Comment
		{
			get
			{
				return this._comment;
			}
			set
			{
				this._comment = value;
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x000092E6 File Offset: 0x000082E6
		// (set) Token: 0x06000D7B RID: 3451 RVA: 0x000092DD File Offset: 0x000082DD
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

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x000092F7 File Offset: 0x000082F7
		// (set) Token: 0x06000D7D RID: 3453 RVA: 0x000092EE File Offset: 0x000082EE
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

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x000092FF File Offset: 0x000082FF
		// (set) Token: 0x06000D80 RID: 3456 RVA: 0x00009307 File Offset: 0x00008307
		public string MobilePhone
		{
			get
			{
				return this._mobilePhone;
			}
			set
			{
				this._mobilePhone = value;
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x00009310 File Offset: 0x00008310
		// (set) Token: 0x06000D82 RID: 3458 RVA: 0x00009318 File Offset: 0x00008318
		public string DPassword
		{
			get
			{
				return this._DPassword;
			}
			set
			{
				this._DPassword = value;
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x00009321 File Offset: 0x00008321
		// (set) Token: 0x06000D84 RID: 3460 RVA: 0x00009329 File Offset: 0x00008329
		public string Photo
		{
			get
			{
				return this._photo;
			}
			set
			{
				this._photo = value;
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x0000933B File Offset: 0x0000833B
		// (set) Token: 0x06000D85 RID: 3461 RVA: 0x00009332 File Offset: 0x00008332
		public string CName
		{
			get
			{
				return this._cname;
			}
			set
			{
				this._cname = value;
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x0000934C File Offset: 0x0000834C
		// (set) Token: 0x06000D87 RID: 3463 RVA: 0x00009343 File Offset: 0x00008343
		public string AliasAccount
		{
			get
			{
				return this._aliasaccount;
			}
			set
			{
				this._aliasaccount = value;
			}
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x0000935D File Offset: 0x0000835D
		// (set) Token: 0x06000D89 RID: 3465 RVA: 0x00009354 File Offset: 0x00008354
		public string StudentCode
		{
			get
			{
				return this._studentcode;
			}
			set
			{
				this._studentcode = value;
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x0000936E File Offset: 0x0000836E
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x00009365 File Offset: 0x00008365
		public string TeacherNo
		{
			get
			{
				return this._teacherno;
			}
			set
			{
				this._teacherno = value;
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x0000937F File Offset: 0x0000837F
		// (set) Token: 0x06000D8D RID: 3469 RVA: 0x00009376 File Offset: 0x00008376
		public string IDCardNo
		{
			get
			{
				return this._idcardno;
			}
			set
			{
				this._idcardno = value;
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x00009390 File Offset: 0x00008390
		// (set) Token: 0x06000D8F RID: 3471 RVA: 0x00009387 File Offset: 0x00008387
		public string ClientId
		{
			get
			{
				return this._clientId;
			}
			set
			{
				this._clientId = value;
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x00009398 File Offset: 0x00008398
		// (set) Token: 0x06000D92 RID: 3474 RVA: 0x000093A0 File Offset: 0x000083A0
		public int IsFace
		{
			get
			{
				return this._isFace;
			}
			set
			{
				this._isFace = value;
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x000093A9 File Offset: 0x000083A9
		// (set) Token: 0x06000D94 RID: 3476 RVA: 0x000093B1 File Offset: 0x000083B1
		public int IsActivated
		{
			get
			{
				return this._isActivated;
			}
			set
			{
				this._isActivated = value;
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x000093BA File Offset: 0x000083BA
		// (set) Token: 0x06000D96 RID: 3478 RVA: 0x000093C2 File Offset: 0x000083C2
		public DateTime ActivateTime
		{
			get
			{
				return this._activateTime;
			}
			set
			{
				this._activateTime = value;
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x000093CB File Offset: 0x000083CB
		// (set) Token: 0x06000D98 RID: 3480 RVA: 0x000093D3 File Offset: 0x000083D3
		public string UserName
		{
			get
			{
				return this._userName;
			}
			set
			{
				this._userName = value;
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x000093DC File Offset: 0x000083DC
		// (set) Token: 0x06000D9A RID: 3482 RVA: 0x000093E4 File Offset: 0x000083E4
		public string AppVersion
		{
			get
			{
				return this._appVersion;
			}
			set
			{
				this._appVersion = value;
			}
		}

		// Token: 0x04000681 RID: 1665
		private Guid _applicationid;

		// Token: 0x04000682 RID: 1666
		private Guid _userid;

		// Token: 0x04000683 RID: 1667
		private string _password;

		// Token: 0x04000684 RID: 1668
		private int _passwordformat;

		// Token: 0x04000685 RID: 1669
		private string _passwordsalt;

		// Token: 0x04000686 RID: 1670
		private string _mobilepin;

		// Token: 0x04000687 RID: 1671
		private string _email;

		// Token: 0x04000688 RID: 1672
		private string _loweredemail;

		// Token: 0x04000689 RID: 1673
		private string _passwordquestion;

		// Token: 0x0400068A RID: 1674
		private string _passwordanswer;

		// Token: 0x0400068B RID: 1675
		private bool _isapproved;

		// Token: 0x0400068C RID: 1676
		private bool _islockedout;

		// Token: 0x0400068D RID: 1677
		private DateTime _createdate;

		// Token: 0x0400068E RID: 1678
		private DateTime _lastlogindate;

		// Token: 0x0400068F RID: 1679
		private DateTime _lastpasswordchangeddate;

		// Token: 0x04000690 RID: 1680
		private DateTime _lastlockoutdate;

		// Token: 0x04000691 RID: 1681
		private int _failedpasswordattemptcount;

		// Token: 0x04000692 RID: 1682
		private DateTime _failedpasswordattemptwindowstart;

		// Token: 0x04000693 RID: 1683
		private int _failedpasswordanswerattemptcount;

		// Token: 0x04000694 RID: 1684
		private DateTime _failedpasswordanswerattemptwindowstart;

		// Token: 0x04000695 RID: 1685
		private string _comment;

		// Token: 0x04000696 RID: 1686
		private int _columnid;

		// Token: 0x04000697 RID: 1687
		private string _columnpath;

		// Token: 0x04000698 RID: 1688
		private string _mobilePhone;

		// Token: 0x04000699 RID: 1689
		private string _DPassword;

		// Token: 0x0400069A RID: 1690
		private string _photo;

		// Token: 0x0400069B RID: 1691
		private string _cname;

		// Token: 0x0400069C RID: 1692
		private string _aliasaccount;

		// Token: 0x0400069D RID: 1693
		private string _studentcode;

		// Token: 0x0400069E RID: 1694
		private string _teacherno;

		// Token: 0x0400069F RID: 1695
		private string _idcardno;

		// Token: 0x040006A0 RID: 1696
		private string _clientId;

		// Token: 0x040006A1 RID: 1697
		private int _isFace;

		// Token: 0x040006A2 RID: 1698
		private int _isActivated;

		// Token: 0x040006A3 RID: 1699
		private DateTime _activateTime;

		// Token: 0x040006A4 RID: 1700
		private string _userName;

		// Token: 0x040006A5 RID: 1701
		public string ICCardNo;

		// Token: 0x040006A6 RID: 1702
		private string _appVersion;
	}
}
