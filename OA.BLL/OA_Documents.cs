using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000036 RID: 54
	public class OA_Documents
	{
		// Token: 0x060002CB RID: 715 RVA: 0x00031CE4 File Offset: 0x0002FEE4
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("DocID", "OA_Documents");
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00031CF8 File Offset: 0x0002FEF8
		public bool Exists(int DocID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Documents");
			stringBuilder.Append(" where DocID=@DocID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DocID", SqlDbType.Int, 4)
			};
			array[0].Value = DocID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00031D58 File Offset: 0x0002FF58
		public int Add(OA_Documents model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Documents(");
			stringBuilder.Append("DocNum,KeyWord,DocTitle,SubTitle,SendUser,SendTime,SendFrom,ToType,ToID,FileType,FilePath,Remark)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@DocNum,@KeyWord,@DocTitle,@SubTitle,@SendUser,@SendTime,@SendFrom,@ToType,@ToID,@FileType,@FilePath,@Remark)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DocNum", SqlDbType.VarChar, 50),
				new SqlParameter("@KeyWord", SqlDbType.NVarChar, 50),
				new SqlParameter("@DocTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@SubTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@SendUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SendTime", SqlDbType.DateTime, 3),
				new SqlParameter("@SendFrom", SqlDbType.NVarChar, 50),
				new SqlParameter("@ToType", SqlDbType.Int, 4),
				new SqlParameter("@ToID", SqlDbType.VarChar, 500),
				new SqlParameter("@FileType", SqlDbType.VarChar, 10),
				new SqlParameter("@FilePath", SqlDbType.NVarChar, 100),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255)
			};
			array[0].Value = model.DocNum;
			array[1].Value = model.KeyWord;
			array[2].Value = model.DocTitle;
			array[3].Value = model.SubTitle;
			array[4].Value = Guid.NewGuid();
			array[5].Value = model.SendTime;
			array[6].Value = model.SendFrom;
			array[7].Value = model.ToType;
			array[8].Value = model.ToID;
			array[9].Value = model.FileType;
			array[10].Value = model.FilePath;
			array[11].Value = model.Remark;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00031F54 File Offset: 0x00030154
		public bool Update(OA_Documents model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Documents set ");
			stringBuilder.Append("DocNum=@DocNum,");
			stringBuilder.Append("KeyWord=@KeyWord,");
			stringBuilder.Append("DocTitle=@DocTitle,");
			stringBuilder.Append("SubTitle=@SubTitle,");
			stringBuilder.Append("SendUser=@SendUser,");
			stringBuilder.Append("SendTime=@SendTime,");
			stringBuilder.Append("SendFrom=@SendFrom,");
			stringBuilder.Append("ToType=@ToType,");
			stringBuilder.Append("ToID=@ToID,");
			stringBuilder.Append("FileType=@FileType,");
			stringBuilder.Append("FilePath=@FilePath,");
			stringBuilder.Append("Remark=@Remark");
			stringBuilder.Append(" where DocID=@DocID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DocNum", SqlDbType.VarChar, 50),
				new SqlParameter("@KeyWord", SqlDbType.NVarChar, 50),
				new SqlParameter("@DocTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@SubTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@SendUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SendTime", SqlDbType.DateTime, 3),
				new SqlParameter("@SendFrom", SqlDbType.NVarChar, 50),
				new SqlParameter("@ToType", SqlDbType.Int, 4),
				new SqlParameter("@ToID", SqlDbType.VarChar, 500),
				new SqlParameter("@FileType", SqlDbType.VarChar, 10),
				new SqlParameter("@FilePath", SqlDbType.NVarChar, 100),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255),
				new SqlParameter("@DocID", SqlDbType.Int, 4)
			};
			array[0].Value = model.DocNum;
			array[1].Value = model.KeyWord;
			array[2].Value = model.DocTitle;
			array[3].Value = model.SubTitle;
			array[4].Value = model.SendUser;
			array[5].Value = model.SendTime;
			array[6].Value = model.SendFrom;
			array[7].Value = model.ToType;
			array[8].Value = model.ToID;
			array[9].Value = model.FileType;
			array[10].Value = model.FilePath;
			array[11].Value = model.Remark;
			array[12].Value = model.DocID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x000321E0 File Offset: 0x000303E0
		public bool Delete(int DocID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Documents ");
			stringBuilder.Append(" where DocID=@DocID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DocID", SqlDbType.Int, 4)
			};
			array[0].Value = DocID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00032248 File Offset: 0x00030448
		public bool DeleteList(string DocIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Documents ");
			stringBuilder.Append(" where DocID in (" + DocIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00032294 File Offset: 0x00030494
		public OA_Documents GetModel(int DocID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 DocID,DocNum,KeyWord,DocTitle,SubTitle,SendUser,SendTime,SendFrom,ToType,ToID,FileType,FilePath,Remark from OA_Documents ");
			stringBuilder.Append(" where DocID=@DocID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DocID", SqlDbType.Int, 4)
			};
			array[0].Value = DocID;
			new OA_Documents();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00032334 File Offset: 0x00030534
		public OA_Documents DataRowToModel(DataRow row)
		{
			OA_Documents oa_Documents = new OA_Documents();
			if (row != null)
			{
				if (row["DocID"] != null && row["DocID"].ToString() != "")
				{
					oa_Documents.DocID = int.Parse(row["DocID"].ToString());
				}
				if (row["DocNum"] != null)
				{
					oa_Documents.DocNum = row["DocNum"].ToString();
				}
				if (row["KeyWord"] != null)
				{
					oa_Documents.KeyWord = row["KeyWord"].ToString();
				}
				if (row["DocTitle"] != null)
				{
					oa_Documents.DocTitle = row["DocTitle"].ToString();
				}
				if (row["SubTitle"] != null)
				{
					oa_Documents.SubTitle = row["SubTitle"].ToString();
				}
				if (row["SendUser"] != null && row["SendUser"].ToString() != "")
				{
					oa_Documents.SendUser = new Guid(row["SendUser"].ToString());
				}
				if (row["SendTime"] != null && row["SendTime"].ToString() != "")
				{
					oa_Documents.SendTime = new DateTime?(DateTime.Parse(row["SendTime"].ToString()));
				}
				if (row["SendFrom"] != null)
				{
					oa_Documents.SendFrom = row["SendFrom"].ToString();
				}
				if (row["ToType"] != null && row["ToType"].ToString() != "")
				{
					oa_Documents.ToType = new int?(int.Parse(row["ToType"].ToString()));
				}
				if (row["ToID"] != null)
				{
					oa_Documents.ToID = row["ToID"].ToString();
				}
				if (row["FileType"] != null)
				{
					oa_Documents.FileType = row["FileType"].ToString();
				}
				if (row["FilePath"] != null)
				{
					oa_Documents.FilePath = row["FilePath"].ToString();
				}
				if (row["Remark"] != null)
				{
					oa_Documents.Remark = row["Remark"].ToString();
				}
			}
			return oa_Documents;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x000325A4 File Offset: 0x000307A4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DocID,DocNum,KeyWord,DocTitle,SubTitle,SendUser,SendTime,SendFrom,ToType,ToID,FileType,FilePath,Remark ");
			stringBuilder.Append(" FROM OA_Documents ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00032600 File Offset: 0x00030800
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" DocID,DocNum,KeyWord,DocTitle,SubTitle,SendUser,SendTime,SendFrom,ToType,ToID,FileType,FilePath,Remark ");
			stringBuilder.Append(" FROM OA_Documents ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00032698 File Offset: 0x00030898
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Documents ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x000326F4 File Offset: 0x000308F4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.DocID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Documents T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
