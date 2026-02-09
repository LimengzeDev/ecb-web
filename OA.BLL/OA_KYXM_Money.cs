using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200003E RID: 62
	public class OA_KYXM_Money
	{
		// Token: 0x06000342 RID: 834 RVA: 0x00037D60 File Offset: 0x00035F60
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("ID", "OA_KYXM_Money");
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00037D74 File Offset: 0x00035F74
		public bool Exists(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_KYXM_Money");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00037DD4 File Offset: 0x00035FD4
		public int Add(OA_KYXM_Money model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_KYXM_Money(");
			stringBuilder.Append("ParentID,AllOfMoney,SpentOfMonty,About,UserOfBaoXiao,UserOfJingBan,Depth,Path,Name,ProjectID,SpentTime,UseOfMoney)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ParentID,@AllOfMoney,@SpentOfMonty,@About,@UserOfBaoXiao,@UserOfJingBan,@Depth,@Path,@Name,@ProjectID,@SpentTime,@UseOfMoney)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@AllOfMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@SpentOfMonty", SqlDbType.Decimal, 9),
				new SqlParameter("@About", SqlDbType.NVarChar, -1),
				new SqlParameter("@UserOfBaoXiao", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserOfJingBan", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Depth", SqlDbType.Int, 4),
				new SqlParameter("@Path", SqlDbType.NVarChar, 100),
				new SqlParameter("@Name", SqlDbType.NVarChar, 256),
				new SqlParameter("@ProjectID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SpentTime", SqlDbType.DateTime),
				new SqlParameter("@UseOfMoney", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.ParentID;
			array[1].Value = model.AllOfMoney;
			array[2].Value = model.SpentOfMonty;
			array[3].Value = model.About;
			array[4].Value = model.UserOfBaoXiao;
			array[5].Value = model.UserOfJingBan;
			array[6].Value = model.Depth;
			array[7].Value = model.Path;
			array[8].Value = model.Name;
			array[9].Value = model.ProjectID;
			array[10].Value = model.SpentTime;
			array[11].Value = model.UseOfMoney;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00037FE0 File Offset: 0x000361E0
		public bool Update(OA_KYXM_Money model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_KYXM_Money set ");
			stringBuilder.Append("ParentID=@ParentID,");
			stringBuilder.Append("AllOfMoney=@AllOfMoney,");
			stringBuilder.Append("SpentOfMonty=@SpentOfMonty,");
			stringBuilder.Append("About=@About,");
			stringBuilder.Append("UserOfBaoXiao=@UserOfBaoXiao,");
			stringBuilder.Append("UserOfJingBan=@UserOfJingBan,");
			stringBuilder.Append("Depth=@Depth,");
			stringBuilder.Append("Path=@Path,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("ProjectID=@ProjectID,");
			stringBuilder.Append("SpentTime=@SpentTime,");
			stringBuilder.Append("UseOfMoney=@UseOfMoney");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@AllOfMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@SpentOfMonty", SqlDbType.Decimal, 9),
				new SqlParameter("@About", SqlDbType.NVarChar, -1),
				new SqlParameter("@UserOfBaoXiao", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserOfJingBan", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Depth", SqlDbType.Int, 4),
				new SqlParameter("@Path", SqlDbType.NVarChar, 100),
				new SqlParameter("@Name", SqlDbType.NVarChar, 256),
				new SqlParameter("@ProjectID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SpentTime", SqlDbType.DateTime),
				new SqlParameter("@UseOfMoney", SqlDbType.NVarChar, -1),
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = model.ParentID;
			array[1].Value = model.AllOfMoney;
			array[2].Value = model.SpentOfMonty;
			array[3].Value = model.About;
			array[4].Value = model.UserOfBaoXiao;
			array[5].Value = model.UserOfJingBan;
			array[6].Value = model.Depth;
			array[7].Value = model.Path;
			array[8].Value = model.Name;
			array[9].Value = model.ProjectID;
			array[10].Value = model.SpentTime;
			array[11].Value = model.UseOfMoney;
			array[12].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00038278 File Offset: 0x00036478
		public bool Delete(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_KYXM_Money ");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000347 RID: 839 RVA: 0x000382E0 File Offset: 0x000364E0
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_KYXM_Money ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0003832C File Offset: 0x0003652C
		public OA_KYXM_Money GetModel(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ParentID,AllOfMoney,SpentOfMonty,About,UserOfBaoXiao,UserOfJingBan,Depth,Path,Name,ProjectID,SpentTime,UseOfMoney from OA_KYXM_Money ");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			new OA_KYXM_Money();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x000383CC File Offset: 0x000365CC
		public OA_KYXM_Money DataRowToModel(DataRow row)
		{
			OA_KYXM_Money oa_KYXM_Money = new OA_KYXM_Money();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					oa_KYXM_Money.ID = int.Parse(row["ID"].ToString());
				}
				if (row["ParentID"] != null && row["ParentID"].ToString() != "")
				{
					oa_KYXM_Money.ParentID = new int?(int.Parse(row["ParentID"].ToString()));
				}
				if (row["AllOfMoney"] != null && row["AllOfMoney"].ToString() != "")
				{
					oa_KYXM_Money.AllOfMoney = new decimal?(decimal.Parse(row["AllOfMoney"].ToString()));
				}
				if (row["SpentOfMonty"] != null && row["SpentOfMonty"].ToString() != "")
				{
					oa_KYXM_Money.SpentOfMonty = new decimal?(decimal.Parse(row["SpentOfMonty"].ToString()));
				}
				if (row["About"] != null)
				{
					oa_KYXM_Money.About = row["About"].ToString();
				}
				if (row["UserOfBaoXiao"] != null && row["UserOfBaoXiao"].ToString() != "")
				{
					oa_KYXM_Money.UserOfBaoXiao = new Guid(row["UserOfBaoXiao"].ToString());
				}
				if (row["UserOfJingBan"] != null && row["UserOfJingBan"].ToString() != "")
				{
					oa_KYXM_Money.UserOfJingBan = new Guid(row["UserOfJingBan"].ToString());
				}
				if (row["Depth"] != null && row["Depth"].ToString() != "")
				{
					oa_KYXM_Money.Depth = new int?(int.Parse(row["Depth"].ToString()));
				}
				if (row["Path"] != null)
				{
					oa_KYXM_Money.Path = row["Path"].ToString();
				}
				if (row["Name"] != null)
				{
					oa_KYXM_Money.Name = row["Name"].ToString();
				}
				if (row["ProjectID"] != null && row["ProjectID"].ToString() != "")
				{
					oa_KYXM_Money.ProjectID = new Guid(row["ProjectID"].ToString());
				}
				if (row["SpentTime"] != null && row["SpentTime"].ToString() != "")
				{
					oa_KYXM_Money.SpentTime = new DateTime?(DateTime.Parse(row["SpentTime"].ToString()));
				}
				if (row["UseOfMoney"] != null)
				{
					oa_KYXM_Money.UseOfMoney = row["UseOfMoney"].ToString();
				}
			}
			return oa_KYXM_Money;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x000386F0 File Offset: 0x000368F0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ParentID,AllOfMoney,SpentOfMonty,b.DictText AboutName,a.About,UserOfBaoXiao,UserOfJingBan,Depth,Path,Name,ProjectID,SpentTime,UseOfMoney ");
			stringBuilder.Append(" FROM OA_KYXM_Money a left join Site_Dictionary b on a.About=b.DictValue and b.DictTypeId=93 ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0003874C File Offset: 0x0003694C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ParentID,AllOfMoney,SpentOfMonty,About,UserOfBaoXiao,UserOfJingBan,Depth,Path,Name,ProjectID,SpentTime,UseOfMoney ");
			stringBuilder.Append(" FROM OA_KYXM_Money ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x000387E4 File Offset: 0x000369E4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_KYXM_Money ");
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

		// Token: 0x0600034D RID: 845 RVA: 0x00038840 File Offset: 0x00036A40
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_KYXM_Money T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x000388F4 File Offset: 0x00036AF4
		public string GetAllParentMoney(Guid projectId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT SUM(AllOfMoney) FROM dbo.OA_KYXM_Money ");
			stringBuilder.Append("WHERE ProjectID = '" + projectId + "' AND Depth=0");
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single != null)
			{
				return single.ToString();
			}
			return "0.00";
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0003894C File Offset: 0x00036B4C
		public string GetAllChildMoney(Guid projectId, int moneyId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT SUM(AllOfMoney) FROM dbo.OA_KYXM_Money ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"WHERE ProjectID = '",
				projectId,
				"' AND Depth=1 AND ParentID = '",
				moneyId.ToString(),
				"'"
			}));
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single != null)
			{
				return single.ToString();
			}
			return "0.00";
		}

		// Token: 0x06000350 RID: 848 RVA: 0x000389C8 File Offset: 0x00036BC8
		public bool UpdataSpentData(int ParentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("UPDATE dbo.OA_KYXM_Money ");
			stringBuilder.Append(" SET SpentOfMonty = (");
			stringBuilder.Append(" SELECT ISNULL(SUM(AllOfMoney),0 ) FROM dbo.OA_KYXM_Money WHERE ParentID =@Id AND Depth = 1  ");
			stringBuilder.Append(") WHERE Id = @Id AND Depth = 0");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = ParentId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
