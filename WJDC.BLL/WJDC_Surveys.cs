using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WJDC.Model;
using YunEdu.DBUtility;

namespace WJDC.BLL
{
	// Token: 0x02000008 RID: 8
	public class WJDC_Surveys
	{
		// Token: 0x0600005A RID: 90 RVA: 0x00006734 File Offset: 0x00004934
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_WJDC_Surveys_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00006798 File Offset: 0x00004998
		public bool Add(WJDC_Surveys model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into WJDC_Surveys(");
			stringBuilder.Append("Id,Title,Memo,ViewType,RoelObjects,StartDate,EndDate,IsAnonymity,AnswerNum,CreateDate,CreateUserId,ColumnId,ColumnPath,TermId,SchoolYear,Status)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@Title,@Memo,@ViewType,@RoelObjects,@StartDate,@EndDate,@IsAnonymity,@AnswerNum,@CreateDate,@CreateUserId,@ColumnId,@ColumnPath,@TermId,@SchoolYear,@Status)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Title", SqlDbType.NVarChar, 256),
				new SqlParameter("@Memo", SqlDbType.NVarChar, -1),
				new SqlParameter("@ViewType", SqlDbType.Int, 4),
				new SqlParameter("@RoelObjects", SqlDbType.NVarChar, 50),
				new SqlParameter("@StartDate", SqlDbType.DateTime),
				new SqlParameter("@EndDate", SqlDbType.DateTime),
				new SqlParameter("@IsAnonymity", SqlDbType.Bit, 1),
				new SqlParameter("@AnswerNum", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@Status", SqlDbType.NVarChar, 1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.Title;
			array[2].Value = model.Memo;
			array[3].Value = model.ViewType;
			array[4].Value = model.RoelObjects;
			array[5].Value = model.StartDate;
			array[6].Value = model.EndDate;
			array[7].Value = model.IsAnonymity;
			array[8].Value = model.AnswerNum;
			array[9].Value = model.CreateDate;
			array[10].Value = model.CreateUserId;
			array[11].Value = model.ColumnId;
			array[12].Value = model.ColumnPath;
			array[13].Value = model.TermId;
			array[14].Value = model.SchoolYear;
			array[15].Value = model.Status;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00006A50 File Offset: 0x00004C50
		public bool Update(WJDC_Surveys model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update WJDC_Surveys set ");
			stringBuilder.Append("Title=@Title,");
			stringBuilder.Append("Memo=@Memo,");
			stringBuilder.Append("ViewType=@ViewType,");
			stringBuilder.Append("RoelObjects=@RoelObjects,");
			stringBuilder.Append("StartDate=@StartDate,");
			stringBuilder.Append("EndDate=@EndDate,");
			stringBuilder.Append("IsAnonymity=@IsAnonymity,");
			stringBuilder.Append("AnswerNum=@AnswerNum,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("Status=@Status");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Title", SqlDbType.NVarChar, 256),
				new SqlParameter("@Memo", SqlDbType.NVarChar, -1),
				new SqlParameter("@ViewType", SqlDbType.Int, 4),
				new SqlParameter("@RoelObjects", SqlDbType.NVarChar, 50),
				new SqlParameter("@StartDate", SqlDbType.DateTime),
				new SqlParameter("@EndDate", SqlDbType.DateTime),
				new SqlParameter("@IsAnonymity", SqlDbType.Bit, 1),
				new SqlParameter("@AnswerNum", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@Status", SqlDbType.NVarChar, 1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Title;
			array[1].Value = model.Memo;
			array[2].Value = model.ViewType;
			array[3].Value = model.RoelObjects;
			array[4].Value = model.StartDate;
			array[5].Value = model.EndDate;
			array[6].Value = model.IsAnonymity;
			array[7].Value = model.AnswerNum;
			array[8].Value = model.CreateDate;
			array[9].Value = model.CreateUserId;
			array[10].Value = model.ColumnId;
			array[11].Value = model.ColumnPath;
			array[12].Value = model.TermId;
			array[13].Value = model.SchoolYear;
			array[14].Value = model.Status;
			array[15].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00006DA4 File Offset: 0x00004FA4
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("WJDC_Surveys_DeleteAll", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00006E04 File Offset: 0x00005004
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from WJDC_Surveys ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00006E60 File Offset: 0x00005060
		public WJDC_Surveys GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from WJDC_Surveys ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			WJDC_Surveys wjdc_Surveys = new WJDC_Surveys();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			WJDC_Surveys result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00006F18 File Offset: 0x00005118
		public WJDC_Surveys DataRowToModel(DataRow row)
		{
			WJDC_Surveys wjdc_Surveys = new WJDC_Surveys();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wjdc_Surveys.Id = new Guid(row["Id"].ToString());
				}
				if (row["Title"] != null)
				{
					wjdc_Surveys.Title = row["Title"].ToString();
				}
				if (row["Memo"] != null)
				{
					wjdc_Surveys.Memo = row["Memo"].ToString();
				}
				if (row["ViewType"] != null && row["ViewType"].ToString() != "")
				{
					wjdc_Surveys.ViewType = new int?(int.Parse(row["ViewType"].ToString()));
				}
				if (row["RoelObjects"] != null)
				{
					wjdc_Surveys.RoelObjects = row["RoelObjects"].ToString();
				}
				if (row["StartDate"] != null && row["StartDate"].ToString() != "")
				{
					wjdc_Surveys.StartDate = DateTime.Parse(row["StartDate"].ToString());
				}
				if (row["EndDate"] != null && row["EndDate"].ToString() != "")
				{
					wjdc_Surveys.EndDate = DateTime.Parse(row["EndDate"].ToString());
				}
				if (row["IsAnonymity"] != null && row["IsAnonymity"].ToString() != "")
				{
					if (row["IsAnonymity"].ToString() == "1" || row["IsAnonymity"].ToString().ToLower() == "true")
					{
						wjdc_Surveys.IsAnonymity = true;
					}
					else
					{
						wjdc_Surveys.IsAnonymity = false;
					}
				}
				if (row["AnswerNum"] != null && row["AnswerNum"].ToString() != "")
				{
					wjdc_Surveys.AnswerNum = int.Parse(row["AnswerNum"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					wjdc_Surveys.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					wjdc_Surveys.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wjdc_Surveys.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					wjdc_Surveys.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					wjdc_Surveys.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					wjdc_Surveys.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["Status"] != null)
				{
					wjdc_Surveys.Status = row["Status"].ToString();
				}
			}
			return wjdc_Surveys;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000073B0 File Offset: 0x000055B0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM WJDC_Surveys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00007418 File Offset: 0x00005618
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM WJDC_Surveys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000074C4 File Offset: 0x000056C4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM WJDC_Surveys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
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

		// Token: 0x06000064 RID: 100 RVA: 0x00007538 File Offset: 0x00005738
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from WJDC_Surveys T ");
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
