using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;

namespace YunEdu.SSO
{
	// Token: 0x02000032 RID: 50
	[Serializable]
	public class OAuth_NLUsers
	{
		// Token: 0x06000134 RID: 308 RVA: 0x00005704 File Offset: 0x00003904
		public OAuth_NLUsers()
		{
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000136 RID: 310 RVA: 0x0000571C File Offset: 0x0000391C
		// (set) Token: 0x06000135 RID: 309 RVA: 0x0000570F File Offset: 0x0000390F
		public int NLID
		{
			get
			{
				return this._nlid;
			}
			set
			{
				this._nlid = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00005740 File Offset: 0x00003940
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00005734 File Offset: 0x00003934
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

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00005764 File Offset: 0x00003964
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00005758 File Offset: 0x00003958
		public string NLUserName
		{
			get
			{
				return this._nlusername;
			}
			set
			{
				this._nlusername = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00005788 File Offset: 0x00003988
		// (set) Token: 0x0600013B RID: 315 RVA: 0x0000577C File Offset: 0x0000397C
		public string NLPassWord
		{
			get
			{
				return this._nlpassword;
			}
			set
			{
				this._nlpassword = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600013E RID: 318 RVA: 0x000057AC File Offset: 0x000039AC
		// (set) Token: 0x0600013D RID: 317 RVA: 0x000057A0 File Offset: 0x000039A0
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000057C4 File Offset: 0x000039C4
		public OAuth_NLUsers(int NLID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select NLID,UserID,NLUserName,NLPassWord,CreateTime ");
			stringBuilder.Append(" FROM [OAuth_NLUsers] ");
			stringBuilder.Append(" where NLID=@NLID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@NLID", SqlDbType.Int, 4)
			};
			array[0].Value = NLID;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["NLID"] != null && dataSet.Tables[0].Rows[0]["NLID"].ToString() != "")
				{
					this.NLID = int.Parse(dataSet.Tables[0].Rows[0]["NLID"].ToString());
				}
				this.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				if (dataSet.Tables[0].Rows[0]["NLUserName"] != null)
				{
					this.NLUserName = dataSet.Tables[0].Rows[0]["NLUserName"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["NLPassWord"] != null)
				{
					this.NLPassWord = dataSet.Tables[0].Rows[0]["NLPassWord"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["CreateTime"] != null && dataSet.Tables[0].Rows[0]["CreateTime"].ToString() != "")
				{
					this.CreateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateTime"].ToString()));
				}
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00005A74 File Offset: 0x00003C74
		public bool Exists(Guid UserID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from [OAuth_NLUsers]");
			stringBuilder.Append(" where UserID=@UserID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = UserID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00005AD8 File Offset: 0x00003CD8
		public int Add()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into [OAuth_NLUsers] (");
			stringBuilder.Append("UserID,NLUserName,NLPassWord,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@UserID,@NLUserName,@NLPassWord,@CreateTime)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NLUserName", SqlDbType.VarChar, 50),
				new SqlParameter("@NLPassWord", SqlDbType.VarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = this.UserID;
			array[1].Value = this.NLUserName;
			array[2].Value = this.NLPassWord;
			array[3].Value = this.CreateTime;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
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

		// Token: 0x06000142 RID: 322 RVA: 0x00005BEC File Offset: 0x00003DEC
		public bool Update()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update [OAuth_NLUsers] set ");
			stringBuilder.Append("UserID=@UserID,");
			stringBuilder.Append("NLUserName=@NLUserName,");
			stringBuilder.Append("NLPassWord=@NLPassWord,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where NLID=@NLID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NLUserName", SqlDbType.VarChar, 50),
				new SqlParameter("@NLPassWord", SqlDbType.VarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@NLID", SqlDbType.Int, 4)
			};
			array[0].Value = this.UserID;
			array[1].Value = this.NLUserName;
			array[2].Value = this.NLPassWord;
			array[3].Value = this.CreateTime;
			array[4].Value = this.NLID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00005D28 File Offset: 0x00003F28
		public bool Delete(int NLID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from [OAuth_NLUsers] ");
			stringBuilder.Append(" where NLID=@NLID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@NLID", SqlDbType.Int, 4)
			};
			array[0].Value = NLID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00005DA4 File Offset: 0x00003FA4
		public void GetModel(Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select NLID,UserID,NLUserName,NLPassWord,CreateTime ");
			stringBuilder.Append(" FROM [OAuth_NLUsers] ");
			stringBuilder.Append(" where UserId=@UserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = UserId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["NLID"] != null && dataSet.Tables[0].Rows[0]["NLID"].ToString() != "")
				{
					this.NLID = int.Parse(dataSet.Tables[0].Rows[0]["NLID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserID"] != null && dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					this.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["NLUserName"] != null)
				{
					this.NLUserName = dataSet.Tables[0].Rows[0]["NLUserName"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["NLPassWord"] != null)
				{
					this.NLPassWord = dataSet.Tables[0].Rows[0]["NLPassWord"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["CreateTime"] != null && dataSet.Tables[0].Rows[0]["CreateTime"].ToString() != "")
				{
					this.CreateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateTime"].ToString()));
				}
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000060AC File Offset: 0x000042AC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM [OAuth_NLUsers] ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0400006A RID: 106
		private int _nlid;

		// Token: 0x0400006B RID: 107
		private Guid _userid;

		// Token: 0x0400006C RID: 108
		private string _nlusername;

		// Token: 0x0400006D RID: 109
		private string _nlpassword;

		// Token: 0x0400006E RID: 110
		private DateTime? _createtime;
	}
}
