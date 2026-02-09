using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.BLL;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.SSO
{
	// Token: 0x02000038 RID: 56
	public class WebLoginUser
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000173 RID: 371 RVA: 0x000066B4 File Offset: 0x000048B4
		// (set) Token: 0x06000172 RID: 370 RVA: 0x000066A7 File Offset: 0x000048A7
		public int OnlineID
		{
			get
			{
				return this._onlineid;
			}
			set
			{
				this._onlineid = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000175 RID: 373 RVA: 0x000066D8 File Offset: 0x000048D8
		// (set) Token: 0x06000174 RID: 372 RVA: 0x000066CC File Offset: 0x000048CC
		public Guid UserID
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

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000177 RID: 375 RVA: 0x000066FC File Offset: 0x000048FC
		// (set) Token: 0x06000176 RID: 374 RVA: 0x000066F0 File Offset: 0x000048F0
		public string UserName
		{
			get
			{
				return this._username;
			}
			set
			{
				this._username = value;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00006720 File Offset: 0x00004920
		// (set) Token: 0x06000178 RID: 376 RVA: 0x00006714 File Offset: 0x00004914
		public string Ticket
		{
			get
			{
				return this._ticket;
			}
			set
			{
				this._ticket = value;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00006744 File Offset: 0x00004944
		// (set) Token: 0x0600017A RID: 378 RVA: 0x00006738 File Offset: 0x00004938
		public string RoleName
		{
			get
			{
				return this._rolename;
			}
			set
			{
				this._rolename = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00006768 File Offset: 0x00004968
		// (set) Token: 0x0600017C RID: 380 RVA: 0x0000675C File Offset: 0x0000495C
		public string RoleLevels
		{
			get
			{
				return this._rolelevels;
			}
			set
			{
				this._rolelevels = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600017F RID: 383 RVA: 0x0000678C File Offset: 0x0000498C
		// (set) Token: 0x0600017E RID: 382 RVA: 0x00006780 File Offset: 0x00004980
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

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000181 RID: 385 RVA: 0x000067B0 File Offset: 0x000049B0
		// (set) Token: 0x06000180 RID: 384 RVA: 0x000067A4 File Offset: 0x000049A4
		public string CnName
		{
			get
			{
				return this._cnname;
			}
			set
			{
				this._cnname = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000183 RID: 387 RVA: 0x000067D4 File Offset: 0x000049D4
		// (set) Token: 0x06000182 RID: 386 RVA: 0x000067C8 File Offset: 0x000049C8
		public DateTime? LoginTime
		{
			get
			{
				return this._logintime;
			}
			set
			{
				this._logintime = value;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000185 RID: 389 RVA: 0x000067F8 File Offset: 0x000049F8
		// (set) Token: 0x06000184 RID: 388 RVA: 0x000067EC File Offset: 0x000049EC
		public DateTime? RefreshTime
		{
			get
			{
				return this._refreshtime;
			}
			set
			{
				this._refreshtime = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000187 RID: 391 RVA: 0x0000681C File Offset: 0x00004A1C
		// (set) Token: 0x06000186 RID: 390 RVA: 0x00006810 File Offset: 0x00004A10
		public string UserFrom
		{
			get
			{
				return this._userfrom;
			}
			set
			{
				this._userfrom = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00006840 File Offset: 0x00004A40
		// (set) Token: 0x06000188 RID: 392 RVA: 0x00006834 File Offset: 0x00004A34
		public string LoginIP
		{
			get
			{
				return this._loginip;
			}
			set
			{
				this._loginip = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00006864 File Offset: 0x00004A64
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00006858 File Offset: 0x00004A58
		public bool IsValidate
		{
			get
			{
				return this._isvalidate;
			}
			set
			{
				this._isvalidate = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00006888 File Offset: 0x00004A88
		// (set) Token: 0x0600018C RID: 396 RVA: 0x0000687C File Offset: 0x00004A7C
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

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600018F RID: 399 RVA: 0x000068AC File Offset: 0x00004AAC
		// (set) Token: 0x0600018E RID: 398 RVA: 0x000068A0 File Offset: 0x00004AA0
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

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000191 RID: 401 RVA: 0x000068D0 File Offset: 0x00004AD0
		// (set) Token: 0x06000190 RID: 400 RVA: 0x000068C4 File Offset: 0x00004AC4
		public string TName
		{
			get
			{
				return this._tname;
			}
			set
			{
				this._tname = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000193 RID: 403 RVA: 0x000068F4 File Offset: 0x00004AF4
		// (set) Token: 0x06000192 RID: 402 RVA: 0x000068E8 File Offset: 0x00004AE8
		public string Sex
		{
			get
			{
				return this._sex;
			}
			set
			{
				this._sex = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00006918 File Offset: 0x00004B18
		// (set) Token: 0x06000194 RID: 404 RVA: 0x0000690C File Offset: 0x00004B0C
		public string Birthday
		{
			get
			{
				return this._birthday;
			}
			set
			{
				this._birthday = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000197 RID: 407 RVA: 0x0000693C File Offset: 0x00004B3C
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00006930 File Offset: 0x00004B30
		public string UserPhoto
		{
			get
			{
				return this._userphoto;
			}
			set
			{
				this._userphoto = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00006960 File Offset: 0x00004B60
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00006954 File Offset: 0x00004B54
		public string IdCard
		{
			get
			{
				return this._idcard;
			}
			set
			{
				this._idcard = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00006984 File Offset: 0x00004B84
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00006978 File Offset: 0x00004B78
		public string Telephone
		{
			get
			{
				return this._telephone;
			}
			set
			{
				this._telephone = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600019D RID: 413 RVA: 0x000069A8 File Offset: 0x00004BA8
		// (set) Token: 0x0600019C RID: 412 RVA: 0x0000699C File Offset: 0x00004B9C
		public string TeachingSubject
		{
			get
			{
				return this._teachingsubject;
			}
			set
			{
				this._teachingsubject = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600019F RID: 415 RVA: 0x000069CC File Offset: 0x00004BCC
		// (set) Token: 0x0600019E RID: 414 RVA: 0x000069C0 File Offset: 0x00004BC0
		public string XueDuan
		{
			get
			{
				return this._xueduan;
			}
			set
			{
				this._xueduan = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x000069F0 File Offset: 0x00004BF0
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x000069E4 File Offset: 0x00004BE4
		public string ServerType
		{
			get
			{
				return this._servertype;
			}
			set
			{
				this._servertype = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00006A14 File Offset: 0x00004C14
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00006A08 File Offset: 0x00004C08
		public string GradeID
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00006A38 File Offset: 0x00004C38
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00006A2C File Offset: 0x00004C2C
		public string GradeName
		{
			get
			{
				return this._gradename;
			}
			set
			{
				this._gradename = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00006A5C File Offset: 0x00004C5C
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00006A50 File Offset: 0x00004C50
		public string ClassId
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00006A80 File Offset: 0x00004C80
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00006A74 File Offset: 0x00004C74
		public string ClassName
		{
			get
			{
				return this._classname;
			}
			set
			{
				this._classname = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00006AA4 File Offset: 0x00004CA4
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00006A98 File Offset: 0x00004C98
		public string AreaName
		{
			get
			{
				return this._areaname;
			}
			set
			{
				this._areaname = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00006AC8 File Offset: 0x00004CC8
		// (set) Token: 0x060001AC RID: 428 RVA: 0x00006ABC File Offset: 0x00004CBC
		public string SchoolPeriod
		{
			get
			{
				return this._schoolperiod;
			}
			set
			{
				this._schoolperiod = value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00006AEC File Offset: 0x00004CEC
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00006AE0 File Offset: 0x00004CE0
		public string AreaCode
		{
			get
			{
				return this._areacode;
			}
			set
			{
				this._areacode = value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00006B10 File Offset: 0x00004D10
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00006B04 File Offset: 0x00004D04
		public string RoleNames
		{
			get
			{
				return this._rolenames;
			}
			set
			{
				this._rolenames = value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00006B28 File Offset: 0x00004D28
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00006B3F File Offset: 0x00004D3F
		public string PropeCode { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00006B48 File Offset: 0x00004D48
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x00006B5F File Offset: 0x00004D5F
		public string AreaPathName { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00006B68 File Offset: 0x00004D68
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x00006B7F File Offset: 0x00004D7F
		public string resultStr { get; set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x00006B88 File Offset: 0x00004D88
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x00006B9F File Offset: 0x00004D9F
		public string UniqueId { get; set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00006BA8 File Offset: 0x00004DA8
		// (set) Token: 0x060001BB RID: 443 RVA: 0x00006BBF File Offset: 0x00004DBF
		public string Token { get; set; }

		// Token: 0x060001BD RID: 445 RVA: 0x00006BFC File Offset: 0x00004DFC
		public int Add()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into [OAuth_UserOnline] (");
			stringBuilder.Append("UserID,UserName,Ticket,RoleName,Email,LoginTime,RefreshTime,UserFrom,LoginIP,IsValidate,ColumnID,ColumnPath,TName,Sex,Birthday,UserPhoto,IdCard,Telephone,TeachingSubject,XueDuan,ServerType)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@UserID,@UserName,@Ticket,@RoleName,@Email,@LoginTime,@RefreshTime,@UserFrom,@LoginIP,@IsValidate,@ColumnID,@ColumnPath,@TName,@Sex,@Birthday,@UserPhoto,@IdCard,@Telephone,@TeachingSubject,@XueDuan,@ServerType)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.VarChar, 50),
				new SqlParameter("@Ticket", SqlDbType.VarChar, 50),
				new SqlParameter("@RoleName", SqlDbType.VarChar, 50),
				new SqlParameter("@Email", SqlDbType.VarChar, 50),
				new SqlParameter("@LoginTime", SqlDbType.DateTime),
				new SqlParameter("@RefreshTime", SqlDbType.DateTime),
				new SqlParameter("@UserFrom", SqlDbType.VarChar, 50),
				new SqlParameter("@LoginIP", SqlDbType.VarChar, 50),
				new SqlParameter("@IsValidate", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@TName", SqlDbType.NVarChar, 10),
				new SqlParameter("@Sex", SqlDbType.NVarChar, 1),
				new SqlParameter("@Birthday", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserPhoto", SqlDbType.NVarChar, 200),
				new SqlParameter("@IdCard", SqlDbType.NVarChar, 100),
				new SqlParameter("@Telephone", SqlDbType.NVarChar, 100),
				new SqlParameter("@TeachingSubject", SqlDbType.NVarChar, 200),
				new SqlParameter("@XueDuan", SqlDbType.NVarChar, 50),
				new SqlParameter("@ServerType", SqlDbType.VarChar, 10)
			};
			array[0].Value = this.UserID;
			array[1].Value = this.UserName;
			array[2].Value = this.Ticket;
			array[3].Value = this.RoleName;
			array[4].Value = this.Email;
			array[5].Value = this.LoginTime;
			array[6].Value = this.RefreshTime;
			array[7].Value = this.UserFrom;
			array[8].Value = this.LoginIP;
			array[9].Value = this.IsValidate;
			array[10].Value = this.ColumnID;
			array[11].Value = this.ColumnPath;
			array[12].Value = this.TName;
			array[13].Value = this.Sex;
			array[14].Value = this.Birthday;
			array[15].Value = this.UserPhoto;
			array[16].Value = this.IdCard;
			array[17].Value = this.Telephone;
			array[18].Value = this.TeachingSubject;
			array[19].Value = this.XueDuan;
			array[20].Value = this.ServerType;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00006F6C File Offset: 0x0000516C
		public WebLoginUser GetByToken(string Token)
		{
			WebLoginUser webLoginUser = new WebLoginUser();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select OnlineID,UserID,UserName,Ticket,RoleName,Email,LoginTime,RefreshTime,UserFrom,LoginIP,IsValidate,ColumnID,ColumnPath,TName,Sex,Birthday,UserPhoto,IdCard,Telephone,TeachingSubject,XueDuan,ServerType ");
			stringBuilder.Append(" FROM [OAuth_UserOnline] ");
			stringBuilder.Append(" where Ticket=@Ticket ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Ticket", SqlDbType.VarChar, 50)
			};
			array[0].Value = Token;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			WebLoginUser result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["OnlineID"] != null && dataSet.Tables[0].Rows[0]["OnlineID"].ToString() != "")
				{
					webLoginUser.OnlineID = int.Parse(dataSet.Tables[0].Rows[0]["OnlineID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserID"] != null && dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					webLoginUser.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
					DataTable classInfos = YunData.GetClassInfos(webLoginUser.UserID.ToString());
					webLoginUser.ClassId = "";
					webLoginUser.ClassName = "";
					if (classInfos != null && classInfos.Rows.Count > 0)
					{
						if (classInfos.Rows[0]["ClassId"] != null)
						{
							webLoginUser.ClassId = classInfos.Rows[0]["ClassId"].ToString();
						}
						if (classInfos.Rows[0]["ClassName"] != null)
						{
							webLoginUser.ClassName = classInfos.Rows[0]["ClassName"].ToString();
						}
						if (classInfos.Rows[0]["GradeID"] != null)
						{
							webLoginUser.GradeID = classInfos.Rows[0]["GradeID"].ToString();
						}
						if (classInfos.Rows[0]["GradeName"] != null)
						{
							webLoginUser.GradeName = classInfos.Rows[0]["GradeName"].ToString();
						}
					}
				}
				if (dataSet.Tables[0].Rows[0]["UserName"] != null)
				{
					webLoginUser.UserName = dataSet.Tables[0].Rows[0]["UserName"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["Ticket"] != null)
				{
					webLoginUser.Ticket = dataSet.Tables[0].Rows[0]["Ticket"].ToString();
					webLoginUser.Token = webLoginUser.Ticket;
				}
				if (dataSet.Tables[0].Rows[0]["RoleName"] != null)
				{
					webLoginUser.RoleName = dataSet.Tables[0].Rows[0]["RoleName"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["Email"] != null)
				{
					webLoginUser.Email = dataSet.Tables[0].Rows[0]["Email"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["LoginTime"] != null && dataSet.Tables[0].Rows[0]["LoginTime"].ToString() != "")
				{
					webLoginUser.LoginTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["LoginTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["RefreshTime"] != null && dataSet.Tables[0].Rows[0]["RefreshTime"].ToString() != "")
				{
					webLoginUser.RefreshTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["RefreshTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["UserFrom"] != null)
				{
					webLoginUser.UserFrom = dataSet.Tables[0].Rows[0]["UserFrom"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["LoginIP"] != null)
				{
					webLoginUser.LoginIP = dataSet.Tables[0].Rows[0]["LoginIP"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["IsValidate"] != null && dataSet.Tables[0].Rows[0]["IsValidate"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsValidate"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsValidate"].ToString().ToLower() == "true")
					{
						webLoginUser.IsValidate = true;
					}
					else
					{
						webLoginUser.IsValidate = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["ColumnID"] != null && dataSet.Tables[0].Rows[0]["ColumnID"].ToString() != "")
				{
					webLoginUser.ColumnID = int.Parse(dataSet.Tables[0].Rows[0]["ColumnID"].ToString());
					if (webLoginUser.ColumnID != 0)
					{
						YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(webLoginUser.ColumnID);
						webLoginUser.AreaName = model.AreaName;
						webLoginUser.SchoolPeriod = model.SchoolPeriod;
						if (model.PropeCode.ToString().Length < 2)
						{
							webLoginUser.PropeCode = model.PropeCode.ToString();
						}
						else
						{
							webLoginUser.PropeCode = model.PropeCode.ToString().Substring(0, 2);
						}
						if (model.ColumnDepth > 3)
						{
							int columnID = int.Parse(model.ColumnPath.Split(new char[]
							{
								'|'
							})[2]);
							webLoginUser.AreaCode = new YunEdu.BLL.BM_Areas().GetModel(columnID).AreaCode;
						}
						else
						{
							webLoginUser.AreaCode = model.AreaCode;
						}
						string text = "";
						string[] array2 = model.ColumnPath.Split(new char[]
						{
							'|'
						});
						for (int i = 0; i < array2.Length - 1; i++)
						{
							if (array2[i] != "")
							{
								text += new YunEdu.BLL.BM_Areas().GetModel(int.Parse(array2[i])).AreaName;
							}
						}
						webLoginUser.AreaPathName = text;
					}
				}
				if (dataSet.Tables[0].Rows[0]["ColumnPath"] != null)
				{
					webLoginUser.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["TName"] != null)
				{
					webLoginUser.TName = dataSet.Tables[0].Rows[0]["TName"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["Sex"] != null)
				{
					webLoginUser.Sex = dataSet.Tables[0].Rows[0]["Sex"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["Birthday"] != null)
				{
					webLoginUser.Birthday = dataSet.Tables[0].Rows[0]["Birthday"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["UserPhoto"] != null)
				{
					webLoginUser.UserPhoto = dataSet.Tables[0].Rows[0]["UserPhoto"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["IdCard"] != null)
				{
					webLoginUser.IdCard = dataSet.Tables[0].Rows[0]["IdCard"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["Telephone"] != null)
				{
					webLoginUser.Telephone = dataSet.Tables[0].Rows[0]["Telephone"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["TeachingSubject"] != null)
				{
					webLoginUser.TeachingSubject = dataSet.Tables[0].Rows[0]["TeachingSubject"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["XueDuan"] != null)
				{
					webLoginUser.XueDuan = dataSet.Tables[0].Rows[0]["XueDuan"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["ServerType"] != null)
				{
					webLoginUser.ServerType = dataSet.Tables[0].Rows[0]["ServerType"].ToString();
				}
				DataTable roles = YunData.GetRoles(webLoginUser.UserID);
				if (roles.Rows.Count > 0)
				{
					foreach (object obj in roles.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						WebLoginUser webLoginUser2 = webLoginUser;
						webLoginUser2.RoleNames = webLoginUser2.RoleNames + dataRow["RoleName"] + ",";
					}
					webLoginUser.RoleNames = webLoginUser.RoleNames.Substring(0, webLoginUser.RoleNames.Length - 1);
				}
				else
				{
					webLoginUser.RoleNames = "";
				}
				webLoginUser.RoleLevels = new YunEdu.BLL.aspnet_Roles().GetRoleLevel(webLoginUser.UserID);
				result = webLoginUser;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00007D80 File Offset: 0x00005F80
		public bool RefreshTokenTime(string Token, string appKey = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update [OAuth_UserOnline] set ");
			stringBuilder.Append("RefreshTime=@RefreshTime");
			stringBuilder.Append(" where Ticket=@Ticket ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RefreshTime", SqlDbType.DateTime),
				new SqlParameter("@Ticket", SqlDbType.VarChar, 50)
			};
			array[0].Value = DateTime.Now;
			array[1].Value = Token;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			bool result;
			if (num > 0)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.Append("update [OAuth_UserLogon] set ");
				stringBuilder.Append("LastUpdateTime=@LastUpdateTime");
				stringBuilder.Append(" where Ticket=@Ticket and AppKey=@AppKey ");
				SqlParameter[] array2 = new SqlParameter[]
				{
					new SqlParameter("@LastUpdateTime", SqlDbType.DateTime),
					new SqlParameter("@Ticket", SqlDbType.VarChar, 50),
					new SqlParameter("@AppKey", SqlDbType.VarChar, 50)
				};
				array2[0].Value = DateTime.Now;
				array2[1].Value = Token;
				array2[2].Value = appKey;
				num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array2, DbHelperSQL.CommonConnection);
				result = (num > 0);
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00007ED8 File Offset: 0x000060D8
		public bool SetWebFrom(string Token, string webSite)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update [OAuth_UserOnline] set ");
			stringBuilder.Append("UserFrom=@UserFrom");
			stringBuilder.Append(" where Ticket=@Ticket ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserFrom", SqlDbType.VarChar, 50),
				new SqlParameter("@Ticket", SqlDbType.VarChar, 50)
			};
			array[0].Value = webSite;
			array[1].Value = Token;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00007F80 File Offset: 0x00006180
		public bool SignOut(string Token)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from [OAuth_UserLogon] ");
			stringBuilder.Append(" where Ticket=@Ticket ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Ticket", SqlDbType.VarChar, 20)
			};
			array[0].Value = Token;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from [OAuth_UserOnline] ");
			stringBuilder.Append(" where Ticket=@Ticket ");
			SqlParameter[] array2 = new SqlParameter[]
			{
				new SqlParameter("@Ticket", SqlDbType.VarChar, 20)
			};
			array2[0].Value = Token;
			num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array2, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00008058 File Offset: 0x00006258
		public bool RemoveNoActiveUser(int activeTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from [OAuth_UserOnline] ");
			stringBuilder.Append(" where RefreshTime < @RefreshTime ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RefreshTime", SqlDbType.DateTime)
			};
			array[0].Value = DateTime.Now.AddMinutes((double)(-(double)activeTime));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x04000083 RID: 131
		private int _onlineid;

		// Token: 0x04000084 RID: 132
		private Guid _userid;

		// Token: 0x04000085 RID: 133
		private string _username;

		// Token: 0x04000086 RID: 134
		private string _ticket;

		// Token: 0x04000087 RID: 135
		private string _rolename;

		// Token: 0x04000088 RID: 136
		private string _email;

		// Token: 0x04000089 RID: 137
		private string _cnname;

		// Token: 0x0400008A RID: 138
		private DateTime? _logintime = new DateTime?(DateTime.Now);

		// Token: 0x0400008B RID: 139
		private DateTime? _refreshtime = new DateTime?(DateTime.Now);

		// Token: 0x0400008C RID: 140
		private string _userfrom;

		// Token: 0x0400008D RID: 141
		private string _loginip;

		// Token: 0x0400008E RID: 142
		private bool _isvalidate = false;

		// Token: 0x0400008F RID: 143
		private string _tname;

		// Token: 0x04000090 RID: 144
		private int _columnid;

		// Token: 0x04000091 RID: 145
		private string _columnpath;

		// Token: 0x04000092 RID: 146
		private string _sex;

		// Token: 0x04000093 RID: 147
		private string _birthday;

		// Token: 0x04000094 RID: 148
		private string _userphoto;

		// Token: 0x04000095 RID: 149
		private string _idcard;

		// Token: 0x04000096 RID: 150
		private string _telephone;

		// Token: 0x04000097 RID: 151
		private string _teachingsubject;

		// Token: 0x04000098 RID: 152
		private string _xueduan;

		// Token: 0x04000099 RID: 153
		private string _servertype;

		// Token: 0x0400009A RID: 154
		private string _areaname;

		// Token: 0x0400009B RID: 155
		private string _classid;

		// Token: 0x0400009C RID: 156
		private string _classname;

		// Token: 0x0400009D RID: 157
		private string _areacode;

		// Token: 0x0400009E RID: 158
		private string _schoolperiod;

		// Token: 0x0400009F RID: 159
		private string _rolenames;

		// Token: 0x040000A0 RID: 160
		private string _gradeid;

		// Token: 0x040000A1 RID: 161
		private string _gradename;

		// Token: 0x040000A2 RID: 162
		private string _rolelevels;
	}
}
