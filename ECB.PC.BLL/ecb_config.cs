using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000012 RID: 18
	public class ecb_config
	{
		// Token: 0x060000DC RID: 220 RVA: 0x0000E9FC File Offset: 0x0000CBFC
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_config");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000EA60 File Offset: 0x0000CC60
		public bool Add(ecb_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_config(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,AttendanceMode,StartPoint,IsContinuousSignOnce,InClassTitle,TestTitle,AfterSchoolBanner,SchoolMotto,SchoolDesc,RedFlagCount,VideoType,TeaWorkTime,TimeSpan,EnableAttedanceMode,IsArriveSchoolAttendance,IsArriveSchoolAttendance_stu,StuWorkTime,InClassAttendType,MaxStuCount)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@AttendanceMode,@StartPoint,@IsContinuousSignOnce,@InClassTitle,@TestTitle,@AfterSchoolBanner,@SchoolMotto,@SchoolDesc,@RedFlagCount,@VideoType,@TeaWorkTime,@TimeSpan,@EnableAttedanceMode,@IsArriveSchoolAttendance,@IsArriveSchoolAttendance_stu,@StuWorkTime,@InClassAttendType,@MaxStuCount)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@AttendanceMode", SqlDbType.NVarChar, 2),
				new SqlParameter("@StartPoint", SqlDbType.Int, 4),
				new SqlParameter("@IsContinuousSignOnce", SqlDbType.Int, 4),
				new SqlParameter("@InClassTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@TestTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@AfterSchoolBanner", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolMotto", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@RedFlagCount", SqlDbType.Int, 4),
				new SqlParameter("@VideoType", SqlDbType.Int, 4),
				new SqlParameter("@TeaWorkTime", SqlDbType.NVarChar, 100),
				new SqlParameter("@TimeSpan", SqlDbType.Int, 4),
				new SqlParameter("@EnableAttedanceMode", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsArriveSchoolAttendance", SqlDbType.Int, 4),
				new SqlParameter("@IsArriveSchoolAttendance_stu", SqlDbType.Int, 4),
				new SqlParameter("@StuWorkTime", SqlDbType.NVarChar, 100),
				new SqlParameter("@InClassAttendType", SqlDbType.Int, 4),
				new SqlParameter("@MaxStuCount", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.AttendanceMode;
			array[4].Value = model.StartPoint;
			array[5].Value = model.IsContinuousSignOnce;
			array[6].Value = model.InClassTitle;
			array[7].Value = model.TestTitle;
			array[8].Value = model.AfterSchoolBanner;
			array[9].Value = model.SchoolMotto;
			array[10].Value = model.SchoolDesc;
			array[11].Value = model.RedFlagCount;
			array[12].Value = model.VideoType;
			array[13].Value = model.TeaWorkTime;
			array[14].Value = model.TimeSpan;
			array[15].Value = model.EnableAttedanceMode;
			array[16].Value = model.IsArriveSchoolAttendance;
			array[17].Value = model.IsArriveSchoolAttendance_stu;
			array[18].Value = model.StuWorkTime;
			array[19].Value = model.InClassAttendType;
			array[20].Value = model.MaxStuCount;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000EDAC File Offset: 0x0000CFAC
		public bool Update(ecb_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_config set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("AttendanceMode=@AttendanceMode,");
			stringBuilder.Append("StartPoint=@StartPoint,");
			stringBuilder.Append("IsContinuousSignOnce=@IsContinuousSignOnce,");
			stringBuilder.Append("InClassTitle=@InClassTitle,");
			stringBuilder.Append("TestTitle=@TestTitle,");
			stringBuilder.Append("AfterSchoolBanner=@AfterSchoolBanner,");
			stringBuilder.Append("SchoolMotto=@SchoolMotto,");
			stringBuilder.Append("SchoolDesc=@SchoolDesc,");
			stringBuilder.Append("RedFlagCount=@RedFlagCount,");
			stringBuilder.Append("QiniuAK=@QiniuAK,");
			stringBuilder.Append("QiniuSK=@QiniuSK,");
			stringBuilder.Append("QiniuBucket=@QiniuBucket,");
			stringBuilder.Append("QiniuDomain=@QiniuDomain,");
			stringBuilder.Append("VideoType=@VideoType,");
			stringBuilder.Append("TeaWorkTime=@TeaWorkTime,");
			stringBuilder.Append("TimeSpan=@TimeSpan,");
			stringBuilder.Append("EnableAttedanceMode=@EnableAttedanceMode,");
			stringBuilder.Append("IsArriveSchoolAttendance=@IsArriveSchoolAttendance,");
			stringBuilder.Append("IsArriveSchoolAttendance_stu=@IsArriveSchoolAttendance_stu,");
			stringBuilder.Append("StuWorkTime=@StuWorkTime,");
			stringBuilder.Append("InClassAttendType=@InClassAttendType,");
			stringBuilder.Append("MaxStuCount=@MaxStuCount");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@AttendanceMode", SqlDbType.NVarChar, 2),
				new SqlParameter("@StartPoint", SqlDbType.Int, 4),
				new SqlParameter("@IsContinuousSignOnce", SqlDbType.Int, 4),
				new SqlParameter("@InClassTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@TestTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@AfterSchoolBanner", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolMotto", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@RedFlagCount", SqlDbType.Int, 4),
				new SqlParameter("@QiniuAK", SqlDbType.NVarChar, 255),
				new SqlParameter("@QiniuSK", SqlDbType.NVarChar, 255),
				new SqlParameter("@QiniuBucket", SqlDbType.NVarChar, 255),
				new SqlParameter("@QiniuDomain", SqlDbType.NVarChar, 255),
				new SqlParameter("@VideoType", SqlDbType.Int, 4),
				new SqlParameter("@TeaWorkTime", SqlDbType.NVarChar, 100),
				new SqlParameter("@TimeSpan", SqlDbType.Int, 4),
				new SqlParameter("@EnableAttedanceMode", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsArriveSchoolAttendance", SqlDbType.Int, 4),
				new SqlParameter("@IsArriveSchoolAttendance_stu", SqlDbType.Int, 4),
				new SqlParameter("@StuWorkTime", SqlDbType.NVarChar, 100),
				new SqlParameter("@InClassAttendType", SqlDbType.Int, 4),
				new SqlParameter("@MaxStuCount", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.AttendanceMode;
			array[3].Value = model.StartPoint;
			array[4].Value = model.IsContinuousSignOnce;
			array[5].Value = model.InClassTitle;
			array[6].Value = model.TestTitle;
			array[7].Value = model.AfterSchoolBanner;
			array[8].Value = model.SchoolMotto;
			array[9].Value = model.SchoolDesc;
			array[10].Value = model.RedFlagCount;
			array[11].Value = model.QiniuAK;
			array[12].Value = model.QiniuSK;
			array[13].Value = model.QiniuBucket;
			array[14].Value = model.QiniuDomain;
			array[15].Value = model.VideoType;
			array[16].Value = model.TeaWorkTime;
			array[17].Value = model.TimeSpan;
			array[18].Value = model.EnableAttedanceMode;
			array[19].Value = model.IsArriveSchoolAttendance;
			array[20].Value = model.IsArriveSchoolAttendance_stu;
			array[21].Value = model.StuWorkTime;
			array[22].Value = model.InClassAttendType;
			array[23].Value = model.MaxStuCount;
			array[24].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000F294 File Offset: 0x0000D494
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_config ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000F30C File Offset: 0x0000D50C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_config ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000F364 File Offset: 0x0000D564
		public ecb_config GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from ecb_config ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_config ecb_config = new ecb_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_config result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000F414 File Offset: 0x0000D614
		public ecb_config DataRowToModel(DataRow row)
		{
			ecb_config ecb_config = new ecb_config();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_config.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_config.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_config.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["AttendanceMode"] != null;
				if (flag5)
				{
					ecb_config.AttendanceMode = row["AttendanceMode"].ToString();
				}
				bool flag6 = row["StartPoint"] != null && row["StartPoint"].ToString() != "";
				if (flag6)
				{
					ecb_config.StartPoint = new int?(int.Parse(row["StartPoint"].ToString()));
				}
				bool flag7 = row["IsContinuousSignOnce"] != null && row["IsContinuousSignOnce"].ToString() != "";
				if (flag7)
				{
					ecb_config.IsContinuousSignOnce = new int?(int.Parse(row["IsContinuousSignOnce"].ToString()));
				}
				bool flag8 = row["InClassTitle"] != null;
				if (flag8)
				{
					ecb_config.InClassTitle = row["InClassTitle"].ToString();
				}
				bool flag9 = row["TestTitle"] != null;
				if (flag9)
				{
					ecb_config.TestTitle = row["TestTitle"].ToString();
				}
				bool flag10 = row["AfterSchoolBanner"] != null;
				if (flag10)
				{
					ecb_config.AfterSchoolBanner = row["AfterSchoolBanner"].ToString();
				}
				bool flag11 = row["SchoolMotto"] != null;
				if (flag11)
				{
					ecb_config.SchoolMotto = row["SchoolMotto"].ToString();
				}
				bool flag12 = row["SchoolDesc"] != null;
				if (flag12)
				{
					ecb_config.SchoolDesc = row["SchoolDesc"].ToString();
				}
				bool flag13 = row["RedFlagCount"] != null && row["RedFlagCount"].ToString() != "";
				if (flag13)
				{
					ecb_config.RedFlagCount = new int?(int.Parse(row["RedFlagCount"].ToString()));
				}
				bool flag14 = row["QiniuAK"] != null;
				if (flag14)
				{
					ecb_config.QiniuAK = row["QiniuAK"].ToString();
				}
				bool flag15 = row["QiniuSK"] != null;
				if (flag15)
				{
					ecb_config.QiniuSK = row["QiniuSK"].ToString();
				}
				bool flag16 = row["QiniuBucket"] != null;
				if (flag16)
				{
					ecb_config.QiniuBucket = row["QiniuBucket"].ToString();
				}
				bool flag17 = row["QiniuDomain"] != null;
				if (flag17)
				{
					ecb_config.QiniuDomain = row["QiniuDomain"].ToString();
				}
				bool flag18 = row["VideoType"] != null && row["VideoType"].ToString() != "";
				if (flag18)
				{
					ecb_config.VideoType = int.Parse(row["VideoType"].ToString());
				}
				bool flag19 = row["TeaWorkTime"] != null;
				if (flag19)
				{
					ecb_config.TeaWorkTime = row["TeaWorkTime"].ToString();
				}
				bool flag20 = row["TimeSpan"] != null && row["TimeSpan"].ToString() != "";
				if (flag20)
				{
					ecb_config.TimeSpan = int.Parse(row["TimeSpan"].ToString());
				}
				bool flag21 = row["EnableAttedanceMode"] != null;
				if (flag21)
				{
					ecb_config.EnableAttedanceMode = row["EnableAttedanceMode"].ToString();
				}
				bool flag22 = row["IsArriveSchoolAttendance"] != null && row["IsArriveSchoolAttendance"].ToString() != "";
				if (flag22)
				{
					ecb_config.IsArriveSchoolAttendance = int.Parse(row["IsArriveSchoolAttendance"].ToString());
				}
				bool flag23 = row["IsArriveSchoolAttendance_stu"] != null && row["IsArriveSchoolAttendance_stu"].ToString() != "";
				if (flag23)
				{
					ecb_config.IsArriveSchoolAttendance_stu = int.Parse(row["IsArriveSchoolAttendance_stu"].ToString());
				}
				bool flag24 = row["StuWorkTime"] != null;
				if (flag24)
				{
					ecb_config.StuWorkTime = row["StuWorkTime"].ToString();
				}
				bool flag25 = row["InClassAttendType"] != null && row["InClassAttendType"].ToString() != "";
				if (flag25)
				{
					ecb_config.InClassAttendType = int.Parse(row["InClassAttendType"].ToString());
				}
				bool flag26 = row["MaxStuCount"] != null && row["MaxStuCount"].ToString() != "";
				if (flag26)
				{
					ecb_config.MaxStuCount = int.Parse(row["MaxStuCount"].ToString());
				}
			}
			return ecb_config;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000FA18 File Offset: 0x0000DC18
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM ecb_config ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000FA7C File Offset: 0x0000DC7C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM ecb_config ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000FB20 File Offset: 0x0000DD20
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_config ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000FB90 File Offset: 0x0000DD90
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_config T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000FC5C File Offset: 0x0000DE5C
		public ecb_config GetModel(string ColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from ecb_config ");
			stringBuilder.Append(" where ColumnPath=@ColumnPath ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnPath", SqlDbType.NChar, 255)
			};
			array[0].Value = ColumnPath;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_config result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000FD04 File Offset: 0x0000DF04
		public DataSet GetListByPage(string fileName, string tabName, string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by " + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, " + fileName + "  from " + tabName);
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000FDDC File Offset: 0x0000DFDC
		public int GetRecordCount(string tabName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM  " + tabName);
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}
	}
}
