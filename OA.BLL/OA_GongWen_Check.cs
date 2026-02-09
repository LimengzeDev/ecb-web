using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000039 RID: 57
	public class OA_GongWen_Check
	{
		// Token: 0x060002FC RID: 764 RVA: 0x00034E3C File Offset: 0x0003303C
		public bool Exists(int CheckID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_Check");
			stringBuilder.Append(" where CheckID=@CheckID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CheckID", SqlDbType.Int, 4)
			};
			array[0].Value = CheckID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00034E9C File Offset: 0x0003309C
		public int Add(OA_GongWen_Check model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_GongWen_Check(");
			stringBuilder.Append("GongWenID,CheckUser,CheckName,LiuChengID,SchoolID,SchoolPath,SchoolName,CheckTime,IsPassed,Remark,UpLoadFile,IsToOther,OtherID,IsCheck)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@GongWenID,@CheckUser,@CheckName,@LiuChengID,@SchoolID,@SchoolPath,@SchoolName,@CheckTime,@IsPassed,@Remark,@UpLoadFile,@IsToOther,@OtherID,@IsCheck)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenID", SqlDbType.Int, 4),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckName", SqlDbType.NVarChar, 50),
				new SqlParameter("@LiuChengID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolPath", SqlDbType.VarChar, 50),
				new SqlParameter("@SchoolName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 1000),
				new SqlParameter("@UpLoadFile", SqlDbType.VarChar, 255),
				new SqlParameter("@IsToOther", SqlDbType.Bit, 1),
				new SqlParameter("@OtherID", SqlDbType.NVarChar, 250),
				new SqlParameter("@IsCheck", SqlDbType.Bit, 1)
			};
			array[0].Value = model.GongWenID;
			array[1].Value = model.CheckUser;
			array[2].Value = model.CheckName;
			array[3].Value = model.LiuChengID;
			array[4].Value = model.SchoolID;
			array[5].Value = model.SchoolPath;
			array[6].Value = model.SchoolName;
			array[7].Value = model.CheckTime;
			array[8].Value = model.IsPassed;
			array[9].Value = model.Remark;
			array[10].Value = model.UpLoadFile;
			array[11].Value = model.IsToOther;
			array[12].Value = model.OtherID;
			array[13].Value = model.IsCheck;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060002FE RID: 766 RVA: 0x000350EC File Offset: 0x000332EC
		public bool Update(OA_GongWen_Check model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_GongWen_Check set ");
			stringBuilder.Append("GongWenID=@GongWenID,");
			stringBuilder.Append("CheckUser=@CheckUser,");
			stringBuilder.Append("CheckName=@CheckName,");
			stringBuilder.Append("LiuChengID=@LiuChengID,");
			stringBuilder.Append("SchoolID=@SchoolID,");
			stringBuilder.Append("SchoolPath=@SchoolPath,");
			stringBuilder.Append("SchoolName=@SchoolName,");
			stringBuilder.Append("CheckTime=@CheckTime,");
			stringBuilder.Append("IsPassed=@IsPassed,");
			stringBuilder.Append("Remark=@Remark,");
			stringBuilder.Append("UpLoadFile=@UpLoadFile,");
			stringBuilder.Append("IsToOther=@IsToOther,");
			stringBuilder.Append("OtherID=@OtherID,");
			stringBuilder.Append("IsCheck=@IsCheck");
			stringBuilder.Append(" where CheckID=@CheckID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenID", SqlDbType.Int, 4),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckName", SqlDbType.NVarChar, 50),
				new SqlParameter("@LiuChengID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolPath", SqlDbType.VarChar, 50),
				new SqlParameter("@SchoolName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 1000),
				new SqlParameter("@UpLoadFile", SqlDbType.VarChar, 255),
				new SqlParameter("@IsToOther", SqlDbType.Bit, 1),
				new SqlParameter("@OtherID", SqlDbType.NVarChar, 250),
				new SqlParameter("@IsCheck", SqlDbType.Bit, 1),
				new SqlParameter("@CheckID", SqlDbType.Int, 4)
			};
			array[0].Value = model.GongWenID;
			array[1].Value = model.CheckUser;
			array[2].Value = model.CheckName;
			array[3].Value = model.LiuChengID;
			array[4].Value = model.SchoolID;
			array[5].Value = model.SchoolPath;
			array[6].Value = model.SchoolName;
			array[7].Value = model.CheckTime;
			array[8].Value = model.IsPassed;
			array[9].Value = model.Remark;
			array[10].Value = model.UpLoadFile;
			array[11].Value = model.IsToOther;
			array[12].Value = model.OtherID;
			array[13].Value = model.IsCheck;
			array[14].Value = model.CheckID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002FF RID: 767 RVA: 0x000353E0 File Offset: 0x000335E0
		public bool Delete(int CheckID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Check ");
			stringBuilder.Append(" where CheckID=@CheckID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CheckID", SqlDbType.Int, 4)
			};
			array[0].Value = CheckID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00035448 File Offset: 0x00033648
		public bool DeleteList(string CheckIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Check ");
			stringBuilder.Append(" where CheckID in (" + CheckIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00035494 File Offset: 0x00033694
		public OA_GongWen_Check GetModel(int CheckID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 CheckID,GongWenID,CheckUser,CheckName,LiuChengID,SchoolID,SchoolPath,SchoolName,CheckTime,IsPassed,Remark,UpLoadFile,IsToOther,OtherID,IsCheck from OA_GongWen_Check ");
			stringBuilder.Append(" where CheckID=@CheckID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CheckID", SqlDbType.Int, 4)
			};
			array[0].Value = CheckID;
			new OA_GongWen_Check();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00035534 File Offset: 0x00033734
		public OA_GongWen_Check DataRowToModel(DataRow row)
		{
			OA_GongWen_Check oa_GongWen_Check = new OA_GongWen_Check();
			if (row != null)
			{
				if (row["CheckID"] != null && row["CheckID"].ToString() != "")
				{
					oa_GongWen_Check.CheckID = int.Parse(row["CheckID"].ToString());
				}
				if (row["GongWenID"] != null && row["GongWenID"].ToString() != "")
				{
					oa_GongWen_Check.GongWenID = new int?(int.Parse(row["GongWenID"].ToString()));
				}
				if (row["CheckUser"] != null && row["CheckUser"].ToString() != "")
				{
					oa_GongWen_Check.CheckUser = new Guid(row["CheckUser"].ToString());
				}
				if (row["CheckName"] != null)
				{
					oa_GongWen_Check.CheckName = row["CheckName"].ToString();
				}
				if (row["LiuChengID"] != null && row["LiuChengID"].ToString() != "")
				{
					oa_GongWen_Check.LiuChengID = new int?(int.Parse(row["LiuChengID"].ToString()));
				}
				if (row["SchoolID"] != null && row["SchoolID"].ToString() != "")
				{
					oa_GongWen_Check.SchoolID = new int?(int.Parse(row["SchoolID"].ToString()));
				}
				if (row["SchoolPath"] != null)
				{
					oa_GongWen_Check.SchoolPath = row["SchoolPath"].ToString();
				}
				if (row["SchoolName"] != null)
				{
					oa_GongWen_Check.SchoolName = row["SchoolName"].ToString();
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					oa_GongWen_Check.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
				if (row["IsPassed"] != null && row["IsPassed"].ToString() != "")
				{
					if (row["IsPassed"].ToString() == "1" || row["IsPassed"].ToString().ToLower() == "true")
					{
						oa_GongWen_Check.IsPassed = true;
					}
					else
					{
						oa_GongWen_Check.IsPassed = false;
					}
				}
				if (row["Remark"] != null)
				{
					oa_GongWen_Check.Remark = row["Remark"].ToString();
				}
				if (row["UpLoadFile"] != null)
				{
					oa_GongWen_Check.UpLoadFile = row["UpLoadFile"].ToString();
				}
				if (row["IsToOther"] != null && row["IsToOther"].ToString() != "")
				{
					if (row["IsToOther"].ToString() == "1" || row["IsToOther"].ToString().ToLower() == "true")
					{
						oa_GongWen_Check.IsToOther = true;
					}
					else
					{
						oa_GongWen_Check.IsToOther = false;
					}
				}
				if (row["OtherID"] != null)
				{
					oa_GongWen_Check.OtherID = row["OtherID"].ToString();
				}
				if (row["IsCheck"] != null && row["IsCheck"].ToString() != "")
				{
					if (row["IsCheck"].ToString() == "1" || row["IsCheck"].ToString().ToLower() == "true")
					{
						oa_GongWen_Check.IsCheck = true;
					}
					else
					{
						oa_GongWen_Check.IsCheck = false;
					}
				}
			}
			return oa_GongWen_Check;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00035930 File Offset: 0x00033B30
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select CheckID,GongWenID,CheckUser,CheckName,LiuChengID,SchoolID,SchoolPath,SchoolName,CheckTime,IsPassed,Remark,UpLoadFile,IsToOther,OtherID,IsCheck ");
			stringBuilder.Append(" FROM OA_GongWen_Check ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0003598C File Offset: 0x00033B8C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" CheckID,GongWenID,CheckUser,CheckName,LiuChengID,SchoolID,SchoolPath,SchoolName,CheckTime,IsPassed,Remark,UpLoadFile,IsToOther,OtherID,IsCheck ");
			stringBuilder.Append(" FROM OA_GongWen_Check ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00035A24 File Offset: 0x00033C24
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_GongWen_Check ");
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

		// Token: 0x06000306 RID: 774 RVA: 0x00035A80 File Offset: 0x00033C80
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
				stringBuilder.Append("order by T.CheckID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_GongWen_Check T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00035B34 File Offset: 0x00033D34
		public List<OA_GongWen_Check> GetModelList(string strWhere)
		{
			DataSet list = this.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00035B5C File Offset: 0x00033D5C
		public List<OA_GongWen_Check> DataTableToList(DataTable dt)
		{
			List<OA_GongWen_Check> list = new List<OA_GongWen_Check>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					OA_GongWen_Check oa_GongWen_Check = this.DataRowToModel(dt.Rows[i]);
					if (oa_GongWen_Check != null)
					{
						list.Add(oa_GongWen_Check);
					}
				}
			}
			return list;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00035BAC File Offset: 0x00033DAC
		public OA_GongWen_Check GetModel(int gongWenId, Guid checkUser)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from OA_GongWen_Check ");
			stringBuilder.Append(" where GongWenID=@GongWenID and CheckUser=@CheckUser");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenID", SqlDbType.Int, 4),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = gongWenId;
			array[1].Value = checkUser;
			new OA_GongWen_Check();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00035C68 File Offset: 0x00033E68
		public OA_GongWen_Check GetModel(int gongWenId, Guid checkUser, string checkId)
		{
			OA_GongWen_Check result = null;
			if (!string.IsNullOrEmpty(checkId))
			{
				result = this.GetModel(int.Parse(checkId));
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("select  top 1 * from OA_GongWen_Check ");
				stringBuilder.Append(" where GongWenID=@GongWenID and CheckUser=@CheckUser");
				SqlParameter[] array = new SqlParameter[]
				{
					new SqlParameter("@GongWenID", SqlDbType.Int, 4),
					new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16)
				};
				array[0].Value = gongWenId;
				array[1].Value = checkUser;
				DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
				if (dataSet.Tables[0].Rows.Count > 0)
				{
					result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
				}
			}
			return result;
		}
	}
}
