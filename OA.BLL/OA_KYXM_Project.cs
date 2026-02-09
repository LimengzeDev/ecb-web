using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200003F RID: 63
	public class OA_KYXM_Project
	{
		// Token: 0x06000352 RID: 850 RVA: 0x00038A50 File Offset: 0x00036C50
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_KYXM_Project");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00038AB0 File Offset: 0x00036CB0
		public bool Add(OA_KYXM_Project model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_KYXM_Project(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,ProjectName,StartTime,EndTime,MasterUser,TbMemberId,ProjectProgress,ProjectState,ReMark,Creator,CreateTime,MoneyId,ProjectType,ComeFrom,WenHao,NameJia,HeTongNum,HeTongMoney,YaoQiu,MoneyState,MoneyAll,MoneySpent,ScienceMaster)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@ProjectName,@StartTime,@EndTime,@MasterUser,@TbMemberId,@ProjectProgress,@ProjectState,@ReMark,@Creator,@CreateTime,@MoneyId,@ProjectType,@ComeFrom,@WenHao,@NameJia,@HeTongNum,@HeTongMoney,@YaoQiu,@MoneyState,@MoneyAll,@MoneySpent,@ScienceMaster)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@ProjectName", SqlDbType.NVarChar, 50),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@MasterUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TbMemberId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectProgress", SqlDbType.NVarChar, -1),
				new SqlParameter("@ProjectState", SqlDbType.Int, 4),
				new SqlParameter("@ReMark", SqlDbType.NVarChar, -1),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@MoneyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectType", SqlDbType.Bit, 1),
				new SqlParameter("@ComeFrom", SqlDbType.NVarChar, -1),
				new SqlParameter("@WenHao", SqlDbType.NVarChar, 100),
				new SqlParameter("@NameJia", SqlDbType.NVarChar, 50),
				new SqlParameter("@HeTongNum", SqlDbType.NVarChar, 50),
				new SqlParameter("@HeTongMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@YaoQiu", SqlDbType.NVarChar, -1),
				new SqlParameter("@MoneyState", SqlDbType.Int, 4),
				new SqlParameter("@MoneyAll", SqlDbType.Decimal, 9),
				new SqlParameter("@MoneySpent", SqlDbType.Decimal, 9),
				new SqlParameter("@ScienceMaster", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ProjectName;
			array[4].Value = model.StartTime;
			array[5].Value = model.EndTime;
			array[6].Value = model.MasterUser;
			array[7].Value = model.TbMemberId;
			array[8].Value = model.ProjectProgress;
			array[9].Value = model.ProjectState;
			array[10].Value = model.ReMark;
			array[11].Value = model.Creator;
			array[12].Value = model.CreateTime;
			array[13].Value = model.MoneyId;
			array[14].Value = model.ProjectType;
			array[15].Value = model.ComeFrom;
			array[16].Value = model.WenHao;
			array[17].Value = model.NameJia;
			array[18].Value = model.HeTongNum;
			array[19].Value = model.HeTongMoney;
			array[20].Value = model.YaoQiu;
			array[21].Value = model.MoneyState;
			array[22].Value = model.MoneyAll;
			array[23].Value = model.MoneySpent;
			array[24].Value = model.ScienceMaster;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00038E74 File Offset: 0x00037074
		public bool Update(OA_KYXM_Project model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_KYXM_Project set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ProjectName=@ProjectName,");
			stringBuilder.Append("StartTime=@StartTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("MasterUser=@MasterUser,");
			stringBuilder.Append("TbMemberId=@TbMemberId,");
			stringBuilder.Append("ProjectProgress=@ProjectProgress,");
			stringBuilder.Append("ProjectState=@ProjectState,");
			stringBuilder.Append("ReMark=@ReMark,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("MoneyId=@MoneyId,");
			stringBuilder.Append("ProjectType=@ProjectType,");
			stringBuilder.Append("ComeFrom=@ComeFrom,");
			stringBuilder.Append("WenHao=@WenHao,");
			stringBuilder.Append("NameJia=@NameJia,");
			stringBuilder.Append("HeTongNum=@HeTongNum,");
			stringBuilder.Append("HeTongMoney=@HeTongMoney,");
			stringBuilder.Append("YaoQiu=@YaoQiu,");
			stringBuilder.Append("MoneyState=@MoneyState,");
			stringBuilder.Append("MoneyAll=@MoneyAll,");
			stringBuilder.Append("MoneySpent=@MoneySpent,");
			stringBuilder.Append("ScienceMaster=@ScienceMaster");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@ProjectName", SqlDbType.NVarChar, 50),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@MasterUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TbMemberId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectProgress", SqlDbType.NVarChar, -1),
				new SqlParameter("@ProjectState", SqlDbType.Int, 4),
				new SqlParameter("@ReMark", SqlDbType.NVarChar, -1),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@MoneyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectType", SqlDbType.Bit, 1),
				new SqlParameter("@ComeFrom", SqlDbType.NVarChar, -1),
				new SqlParameter("@WenHao", SqlDbType.NVarChar, 100),
				new SqlParameter("@NameJia", SqlDbType.NVarChar, 50),
				new SqlParameter("@HeTongNum", SqlDbType.NVarChar, 50),
				new SqlParameter("@HeTongMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@YaoQiu", SqlDbType.NVarChar, -1),
				new SqlParameter("@MoneyState", SqlDbType.Int, 4),
				new SqlParameter("@MoneyAll", SqlDbType.Decimal, 9),
				new SqlParameter("@MoneySpent", SqlDbType.Decimal, 9),
				new SqlParameter("@ScienceMaster", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.ProjectName;
			array[3].Value = model.StartTime;
			array[4].Value = model.EndTime;
			array[5].Value = model.MasterUser;
			array[6].Value = model.TbMemberId;
			array[7].Value = model.ProjectProgress;
			array[8].Value = model.ProjectState;
			array[9].Value = model.ReMark;
			array[10].Value = model.Creator;
			array[11].Value = model.CreateTime;
			array[12].Value = model.MoneyId;
			array[13].Value = model.ProjectType;
			array[14].Value = model.ComeFrom;
			array[15].Value = model.WenHao;
			array[16].Value = model.NameJia;
			array[17].Value = model.HeTongNum;
			array[18].Value = model.HeTongMoney;
			array[19].Value = model.YaoQiu;
			array[20].Value = model.MoneyState;
			array[21].Value = model.MoneyAll;
			array[22].Value = model.MoneySpent;
			array[23].Value = model.ScienceMaster;
			array[24].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00039340 File Offset: 0x00037540
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_KYXM_Project ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x000393A8 File Offset: 0x000375A8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_KYXM_Project ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x000393F4 File Offset: 0x000375F4
		public OA_KYXM_Project GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,ProjectName,StartTime,EndTime,MasterUser,TbMemberId,ProjectProgress,ProjectState,ReMark,Creator,CreateTime,MoneyId,ProjectType,ComeFrom,WenHao,NameJia,HeTongNum,HeTongMoney,YaoQiu,MoneyState,MoneyAll,MoneySpent,ScienceMaster from OA_KYXM_Project ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_KYXM_Project();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00039494 File Offset: 0x00037694
		public OA_KYXM_Project DataRowToModel(DataRow row)
		{
			OA_KYXM_Project oa_KYXM_Project = new OA_KYXM_Project();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_KYXM_Project.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					oa_KYXM_Project.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					oa_KYXM_Project.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ProjectName"] != null)
				{
					oa_KYXM_Project.ProjectName = row["ProjectName"].ToString();
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					oa_KYXM_Project.StartTime = new DateTime?(DateTime.Parse(row["StartTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					oa_KYXM_Project.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["MasterUser"] != null && row["MasterUser"].ToString() != "")
				{
					oa_KYXM_Project.MasterUser = new Guid(row["MasterUser"].ToString());
				}
				if (row["TbMemberId"] != null && row["TbMemberId"].ToString() != "")
				{
					oa_KYXM_Project.TbMemberId = new Guid(row["TbMemberId"].ToString());
				}
				if (row["ProjectProgress"] != null)
				{
					oa_KYXM_Project.ProjectProgress = row["ProjectProgress"].ToString();
				}
				if (row["ProjectState"] != null && row["ProjectState"].ToString() != "")
				{
					oa_KYXM_Project.ProjectState = new int?(int.Parse(row["ProjectState"].ToString()));
				}
				if (row["ReMark"] != null)
				{
					oa_KYXM_Project.ReMark = row["ReMark"].ToString();
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					oa_KYXM_Project.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_KYXM_Project.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["MoneyId"] != null && row["MoneyId"].ToString() != "")
				{
					oa_KYXM_Project.MoneyId = new Guid(row["MoneyId"].ToString());
				}
				if (row["ProjectType"] != null && row["ProjectType"].ToString() != "")
				{
					if (row["ProjectType"].ToString() == "1" || row["ProjectType"].ToString().ToLower() == "true")
					{
						oa_KYXM_Project.ProjectType = true;
					}
					else
					{
						oa_KYXM_Project.ProjectType = false;
					}
				}
				if (row["ComeFrom"] != null)
				{
					oa_KYXM_Project.ComeFrom = row["ComeFrom"].ToString();
				}
				if (row["WenHao"] != null)
				{
					oa_KYXM_Project.WenHao = row["WenHao"].ToString();
				}
				if (row["NameJia"] != null)
				{
					oa_KYXM_Project.NameJia = row["NameJia"].ToString();
				}
				if (row["HeTongNum"] != null)
				{
					oa_KYXM_Project.HeTongNum = row["HeTongNum"].ToString();
				}
				if (row["HeTongMoney"] != null && row["HeTongMoney"].ToString() != "")
				{
					oa_KYXM_Project.HeTongMoney = new decimal?(decimal.Parse(row["HeTongMoney"].ToString()));
				}
				if (row["YaoQiu"] != null)
				{
					oa_KYXM_Project.YaoQiu = row["YaoQiu"].ToString();
				}
				if (row["MoneyState"] != null && row["MoneyState"].ToString() != "")
				{
					oa_KYXM_Project.MoneyState = new int?(int.Parse(row["MoneyState"].ToString()));
				}
				if (row["MoneyAll"] != null && row["MoneyAll"].ToString() != "")
				{
					oa_KYXM_Project.MoneyAll = new decimal?(decimal.Parse(row["MoneyAll"].ToString()));
				}
				if (row["MoneySpent"] != null && row["MoneySpent"].ToString() != "")
				{
					oa_KYXM_Project.MoneySpent = new decimal?(decimal.Parse(row["MoneySpent"].ToString()));
				}
				if (row["ScienceMaster"] != null && row["ScienceMaster"].ToString() != "")
				{
					oa_KYXM_Project.ScienceMaster = new Guid(row["ScienceMaster"].ToString());
				}
			}
			return oa_KYXM_Project;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00039A88 File Offset: 0x00037C88
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,ProjectName,StartTime,EndTime,MasterUser,TbMemberId,ProjectProgress,ProjectState,ReMark,Creator,CreateTime,MoneyId,ProjectType,ComeFrom,WenHao,NameJia,HeTongNum,HeTongMoney,YaoQiu,MoneyState,MoneyAll,MoneySpent,ScienceMaster ");
			stringBuilder.Append(" FROM OA_KYXM_Project ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00039AE4 File Offset: 0x00037CE4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,ProjectName,StartTime,EndTime,MasterUser,TbMemberId,ProjectProgress,ProjectState,ReMark,Creator,CreateTime,MoneyId,ProjectType,ComeFrom,WenHao,NameJia,HeTongNum,HeTongMoney,YaoQiu,MoneyState,MoneyAll,MoneySpent,ScienceMaster ");
			stringBuilder.Append(" FROM OA_KYXM_Project ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00039B7C File Offset: 0x00037D7C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_KYXM_Project ");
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

		// Token: 0x0600035C RID: 860 RVA: 0x00039BD8 File Offset: 0x00037DD8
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
			stringBuilder.Append(")AS Row, T.*  from OA_KYXM_Project T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00039C8C File Offset: 0x00037E8C
		public bool DeleteAllTable(Guid Id)
		{
			int num = 0;
			new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_KYKT_Project_DeleteAll", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00039CE0 File Offset: 0x00037EE0
		public bool UpdataSpentData(Guid projectid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("UPDATE dbo.OA_KYXM_Project  ");
			stringBuilder.Append(" SET MoneySpent = (");
			stringBuilder.Append(" SELECT ISNULL(SUM(AllOfMoney),0 ) FROM dbo.OA_KYXM_Money WHERE ProjectID =@Id AND Depth = 1  ");
			stringBuilder.Append(") WHERE Id = @Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = projectid;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00039D60 File Offset: 0x00037F60
		public DataSet GetExcelData(string where)
		{
			string text = "";
			if (where.Trim() != "")
			{
				text = text + "where " + where;
			}
			return DbHelperSQL.Query(text, null);
		}
	}
}
