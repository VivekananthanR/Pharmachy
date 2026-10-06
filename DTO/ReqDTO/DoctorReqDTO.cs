using chc_pharma_API.Common;
using System.ComponentModel.DataAnnotations;


namespace chc_pharma_API.DTO.ReqDTO
{
    public class DoctorReqDTO
    {

        public string? User_Type { get; set; }
        public long doctors_id { get; set; }
        public long? clinic_id { get; set; }

        // REQUEST (INSERT/UPDATE) 
        public List<long>? specialty_type_ids { get; set; }
        public List<long>? physiotherapy_specialty_type_ids { get; set; }

        // FILTER parameters (single values)
        public long? specialty_type_id { get; set; }
        public string? specialty_type { get; set; }
        public long? physiotherapy_specialty_type_id { get; set; }
        public string? physiotherapy_specialty_type { get; set; }

        //  RESPONSE 
        public string? specialty_type_ids_str { get; set; }
        public string? specialty_types { get; set; }
        public string? physiotherapy_specialty_type_ids_str { get; set; }
        public string? physiotherapy_specialty_types { get; set; }

        public List<DoctorSpecialtyFeeDTO>? doctor_specialties_fees { get; set; }
        public List<PhysiotherapySpecialtyFeeDTO>? physiotherapy_specialties_fees { get; set; }


        public Guid gu_id { get; set; }
        public string? doctor_name { get; set; }
        public string? img_name { get; set; }
        public DateTime? date_of_birth { get; set; }
        public char? gender { get; set; }
        public double? experience { get; set; }
        public string? license_number { get; set; }
        public string qulification { get; set; }
        public bool? is_available_at_clinic { get; set; }
        public bool? is_available_on_call { get; set; }
        public string email_id { get; set; }
        public string? phone_no { get; set; }
        public string? doctor_times { get; set; }

        public List<int> languages { get; set; }
        public string? languages_ids { get; set; }
        public string? languages_names { get; set; }

        public string? about_description { get; set; }

        public bool emerceny_avail { get; set; }
        public int consult_type_id { get; set; }
        public string constult_type { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string? area_name { get; set; }
        public string city { get; set; }
        public long? state_id { get; set; }
        public int? country_id { get; set; }
        public string postal_code { get; set; }
        public string location_latitude { get; set; }
        public string location_longitude { get; set; }
        public double fees { get; set; }
        public string clinic_location_latitude { get; set; }
        public string clinic_location_longitude { get; set; }
        public string clinic_phone_no { get; set; }
        public string clinic_house_no_and_name { get; set; }
        public string clinic_street_name { get; set; }
        public string clinic_area_name { get; set; }
        public string clinic_city { get; set; }
        public long? main_city_id { get; set; }
        public string? main_city { get; set; }
        public string clinic_direction_link { get; set; }
        public string? available_times { get; set; }
        public DateTime? created_datetime { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool? is_active { get; set; }

        public List<DoctorAvailableReqDTO> doctorAvailableList { get; set; }
        public List<DoctorAvailableReqDTO> physiotherapyAvailableList { get; set; }

        #region Query

        //internal static string doctors_check_Validation()
        //{
        //    return $@"SELECT a.doctors_id, a.phone_no, a.email_id 
        //    FROM {Tbl.doctors} AS a
        //    WHERE
        //    (@doctors_id = 0 OR a.doctors_id <> @doctors_id) AND
        //    (
        //        (@phone_no IS NOT NULL AND @email_id IS NOT NULL AND 
        //         a.phone_no = @phone_no AND a.email_id = @email_id) OR
        //        (@phone_no IS NOT NULL AND @email_id IS NULL AND 
        //         a.phone_no = @phone_no) OR
        //        (@phone_no IS NULL AND @email_id IS NOT NULL AND 
        //         a.email_id = @email_id)
        //    )
        //    AND a.is_active = 1";
        //}
        internal static string doctors_check_Validation()
        {
            return $@"
                    SELECT TOP 1
                        d.doctors_id,
                        d.phone_no,
                        d.email_id
                    FROM {Tbl.doctors} d
                    WHERE d.is_active = 1
                      AND d.doctors_id <> @doctors_id
                      AND (
                            d.phone_no = @phone_no
                            OR (@email_id IS NOT NULL AND @email_id <> '' AND d.email_id = @email_id)
                          );";
        }


        internal static string doctors_insert()
        {
            return $@"INSERT INTO {Tbl.doctors}
                (doctor_name,consult_type_id, img_name, date_of_birth, gender, experience, license_number, qulification, is_available_at_clinic, is_available_on_call, email_id,
                phone_no, emerceny_avail, house_no_and_name, street_name, area_name, city, state_id, country_id, postal_code, fees,about_description,doctor_times)
                VALUES( @doctor_name,@consult_type_id, @img_name, @date_of_birth, @gender, @experience, @license_number, @qulification, @is_available_at_clinic, @is_available_on_call, @email_id,
                @phone_no, @emerceny_avail, @house_no_and_name, @street_name, @area_name, @city, @state_id, @country_id, @postal_code, @fees,@about_description,@doctor_times)";
        }

        internal static string doctors_update()
        {
            return $@"UPDATE {Tbl.doctors}
                    SET doctor_name = @doctor_name,consult_type_id=@consult_type_id, img_name = @img_name, date_of_birth = @date_of_birth,
                    gender = @gender, experience = @experience, license_number = @license_number, qulification = @qulification, is_available_at_clinic = @is_available_at_clinic, email_id = @email_id,
                    phone_no = @phone_no, emerceny_avail = @emerceny_avail, house_no_and_name = @house_no_and_name, is_available_on_call = @is_available_on_call,
                    street_name = @street_name,about_description =@about_description,doctor_times =@doctor_times, area_name = @area_name, city = @city, state_id = @state_id, country_id = @country_id, postal_code = @postal_code, fees = @fees
                    WHERE doctors_id =@doctors_id;";
        }

        //internal static string doctors_select()
        //{
        //    return $@"
        //            SET NOCOUNT ON;

        //            SELECT
        //                CASE 
        //                    WHEN EXISTS (
        //                        SELECT 1 FROM {Tbl.doctor_specialty_trans} dst_ut
        //                        WHERE dst_ut.doctors_id = a.doctors_id
        //                    ) AND EXISTS (
        //                        SELECT 1 FROM {Tbl.doctor_physiotheraphy_trans} dt_ut
        //                        WHERE dt_ut.doctors_id = a.doctors_id
        //                    ) THEN 'both'
        //                    WHEN EXISTS (
        //                        SELECT 1 FROM {Tbl.doctor_specialty_trans} dst_ut
        //                        WHERE dst_ut.doctors_id = a.doctors_id
        //                    ) THEN 'doctor'
        //                    WHEN EXISTS (
        //                        SELECT 1 FROM {Tbl.doctor_physiotheraphy_trans} dt_ut
        //                        WHERE dt_ut.doctors_id = a.doctors_id
        //                    ) THEN 'physiotherapy'
        //                    ELSE NULL
        //                END AS user_type,

        //                a.doctors_id,

        //                spec.specialty_type_ids AS specialty_type_ids_str,
        //                spec.specialty_types,

        //                physio_spec.physiotherapy_specialty_type_ids AS physiotherapy_specialty_type_ids_str,
        //                physio_spec.physiotherapy_specialty_types,

        //                a.consult_type_id,
        //                ct.constult_type,

        //                a.gu_id,
        //                a.doctor_name,
        //                a.img_name,
        //                a.date_of_birth,
        //                a.gender,
        //                a.experience,
        //                a.license_number,
        //                a.qulification,
        //                a.is_available_at_clinic,
        //                a.email_id,
        //                a.phone_no,
        //                a.emerceny_avail,
        //                a.house_no_and_name,
        //                a.street_name,
        //                a.area_name,
        //                a.city,
        //                a.state_id,
        //                a.country_id,
        //                a.postal_code,
        //                a.location_latitude,
        //                a.location_longitude,
        //                a.fees,
        //                a.is_available_on_call,
        //                a.is_active,
        //                a.about_description,

        //                lang.languages_ids,
        //                lang.languages_names,

        //                clinic.clinic_id,
        //                clinic.clinic_phone_no,
        //                clinic.clinic_location_latitude,
        //                clinic.clinic_location_longitude,
        //                clinic.clinic_house_no_and_name,
        //                clinic.clinic_street_name,
        //                clinic.clinic_area_name,
        //                clinic.clinic_city,

        //                clinic.main_city_id AS main_city_id,
        //                clinic.main_city    AS main_city

        //            FROM {Tbl.doctors} AS a

        //            LEFT JOIN {Tbl.consult_type} AS ct
        //                ON ct.consult_type_id = a.consult_type_id

        //             OUTER APPLY (
        //                SELECT
        //                    STUFF((
        //                        SELECT ',' + CAST(dl.languages_id AS VARCHAR(20))
        //                        FROM {Tbl.doctor_languages} dl
        //                        WHERE dl.doctors_id = a.doctors_id
        //                        FOR XML PATH(''), TYPE
        //                    ).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS languages_ids,

        //                    STUFF((
        //                        SELECT ', ' + lm.languages_name
        //                        FROM {Tbl.doctor_languages} dl
        //                        INNER JOIN {Tbl.languages_mast} lm
        //                            ON lm.languages_id = dl.languages_id
        //                        WHERE dl.doctors_id = a.doctors_id
        //                        FOR XML PATH(''), TYPE
        //                    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS languages_names
        //            ) lang
        //            OUTER APPLY (
        //                SELECT
        //                    STUFF((
        //                        SELECT ',' + CAST(dst.specialty_type_id AS VARCHAR(20))
        //                        FROM {Tbl.doctor_specialty_trans} dst
        //                        WHERE dst.doctors_id = a.doctors_id
        //                        FOR XML PATH(''), TYPE
        //                    ).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS specialty_type_ids,

        //                    STUFF((
        //                        SELECT ', ' + b2.specialty_type
        //                        FROM {Tbl.doctor_specialty_trans} dst
        //                        INNER JOIN {Tbl.doctors_specialty_type} b2
        //                            ON b2.specialty_type_id = dst.specialty_type_id
        //                        WHERE dst.doctors_id = a.doctors_id
        //                        FOR XML PATH(''), TYPE
        //                    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS specialty_types
        //            ) spec

        //            OUTER APPLY (
        //                SELECT
        //                    STUFF((
        //                        SELECT ',' + CAST(dt.physiotherapy_specialty_type_id AS VARCHAR(20))
        //                        FROM {Tbl.doctor_physiotheraphy_trans} dt
        //                        WHERE dt.doctors_id = a.doctors_id
        //                        FOR XML PATH(''), TYPE
        //                    ).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS physiotherapy_specialty_type_ids,

        //                    STUFF((
        //                        SELECT ', ' + pt.specialty_type
        //                        FROM {Tbl.doctor_physiotheraphy_trans} dt
        //                        INNER JOIN {Tbl.physiotherapy_specialty_type_mast} pt
        //                            ON dt.physiotherapy_specialty_type_id = pt.physiotherapy_specialty_type_id
        //                        WHERE dt.doctors_id = a.doctors_id
        //                        FOR XML PATH(''), TYPE
        //                    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS physiotherapy_specialty_types
        //            ) physio_spec

        //            OUTER APPLY (
        //                SELECT TOP 1
        //                    cm.clinic_id                                           AS clinic_id,
        //                    cm.phone_no                                            AS clinic_phone_no,
        //                    cm.location_latitude                                   AS clinic_location_latitude,
        //                    cm.location_longitude                                  AS clinic_location_longitude,
        //                    cm.house_no_and_name                                   AS clinic_house_no_and_name,
        //                    cm.street_name                                         AS clinic_street_name,
        //                    cm.area_name                                           AS clinic_area_name,
        //                    cm.city                                                AS clinic_city,
        //                    city.city_id                                           AS main_city_id,
        //                    city.city                                              AS main_city,
        //                    x.map_type
        //                FROM (
        //                    SELECT cd.doctors_id, cd.clinic_id, 'doctor' AS map_type
        //                    FROM {Tbl.clinic_doctor} cd

        //                    UNION ALL

        //                    SELECT cp.doctors_id, cp.clinic_id, 'physiotherapy' AS map_type
        //                    FROM {Tbl.clinic_physiotherapy} cp
        //                    WHERE cp.is_active = 1
        //                ) x
        //                INNER JOIN {Tbl.clinic_master} cm
        //                    ON cm.clinic_id = x.clinic_id
        //                LEFT JOIN {Tbl.city} city
        //                    ON city.city_id = cm.main_city_id
        //                WHERE x.doctors_id = a.doctors_id
        //                  AND (
        //                        @User_Type IS NULL OR @User_Type = ''
        //                        OR (@User_Type = 'doctor'        AND x.map_type = 'doctor')
        //                        OR (@User_Type = 'physiotherapy' AND x.map_type = 'physiotherapy')
        //                        OR (@User_Type = 'both')
        //                      )
        //                ORDER BY CASE WHEN x.map_type = 'doctor' THEN 0 ELSE 1 END, cm.clinic_id
        //            ) clinic

        //            WHERE a.is_active = 1

        //            AND (
        //                @User_Type IS NULL OR @User_Type = ''
        //                OR (
        //                    @User_Type = 'doctor'
        //                    AND EXISTS (
        //                        SELECT 1 FROM {Tbl.doctor_specialty_trans} dst_ut
        //                        WHERE dst_ut.doctors_id = a.doctors_id
        //                    )
        //                )
        //                OR (
        //                    @User_Type = 'physiotherapy'
        //                    AND EXISTS (
        //                        SELECT 1 FROM {Tbl.doctor_physiotheraphy_trans} dt_ut
        //                        WHERE dt_ut.doctors_id = a.doctors_id
        //                    )
        //                )
        //                OR (
        //                    @User_Type = 'both'
        //                    AND EXISTS (
        //                        SELECT 1 FROM {Tbl.doctor_specialty_trans} dst_ut
        //                        WHERE dst_ut.doctors_id = a.doctors_id
        //                    )
        //                    AND EXISTS (
        //                        SELECT 1 FROM {Tbl.doctor_physiotheraphy_trans} dt_ut
        //                        WHERE dt_ut.doctors_id = a.doctors_id
        //                    )
        //                )
        //            )

        //            AND (@doctors_id = 0 OR a.doctors_id = @doctors_id)

        //            AND (@consult_type_id = 0 OR a.consult_type_id = @consult_type_id)

        //            AND (@doctor_name IS NULL OR @doctor_name = ''
        //                 OR a.doctor_name LIKE '%' + @doctor_name + '%')

        //            AND (@is_available_at_clinic IS NULL
        //                 OR a.is_available_at_clinic = @is_available_at_clinic)

        //            AND (
        //                @specialty_type_id IS NULL OR @specialty_type_id = 0
        //                OR EXISTS (
        //                    SELECT 1 FROM {Tbl.doctor_specialty_trans} dst2
        //                    WHERE dst2.doctors_id = a.doctors_id
        //                      AND dst2.specialty_type_id = @specialty_type_id
        //                )
        //            )

        //            AND (
        //                @specialty_type IS NULL OR @specialty_type = ''
        //                OR EXISTS (
        //                    SELECT 1
        //                    FROM {Tbl.doctor_specialty_trans} dst3
        //                    INNER JOIN {Tbl.doctors_specialty_type} b3
        //                        ON b3.specialty_type_id = dst3.specialty_type_id
        //                    WHERE dst3.doctors_id = a.doctors_id
        //                      AND b3.specialty_type LIKE '%' + @specialty_type + '%'
        //                )
        //            )

        //            AND (
        //                @physiotherapy_specialty_type_id IS NULL OR @physiotherapy_specialty_type_id = 0
        //                OR EXISTS (
        //                    SELECT 1 FROM {Tbl.doctor_physiotheraphy_trans} dt2
        //                    WHERE dt2.doctors_id = a.doctors_id
        //                      AND dt2.physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id
        //                )
        //            )

        //            AND (
        //                @physiotherapy_specialty_type IS NULL OR @physiotherapy_specialty_type = ''
        //                OR EXISTS (
        //                    SELECT 1
        //                    FROM {Tbl.doctor_physiotheraphy_trans} dt3
        //                    INNER JOIN {Tbl.physiotherapy_specialty_type_mast} pt2
        //                        ON dt3.physiotherapy_specialty_type_id = pt2.physiotherapy_specialty_type_id
        //                    WHERE dt3.doctors_id = a.doctors_id
        //                      AND pt2.specialty_type LIKE '%' + @physiotherapy_specialty_type + '%'
        //                )
        //            )

        //            AND (@phone_no IS NULL OR @phone_no = ''
        //                 OR clinic.clinic_phone_no LIKE '%' + @phone_no + '%')

        //            AND (
        //                @main_city_id = 0
        //                OR clinic.main_city_id = @main_city_id
        //            )

        //            AND (
        //                @main_city IS NULL OR @main_city = ''
        //                OR a.city LIKE '%' + @main_city + '%'
        //                OR clinic.main_city LIKE '%' + @main_city + '%'
        //            )

        //            AND (
        //                @area_name IS NULL OR @area_name = ''
        //                OR clinic.clinic_area_name LIKE '%' + @area_name + '%'
        //            );
        //            ";
        //}
        internal static string doctors_select()
        {
            return $@"
        SET NOCOUNT ON;

        SELECT 
            CASE 
                WHEN EXISTS (SELECT 1 FROM {Tbl.doctor_specialty_trans} dst_ut WHERE dst_ut.doctors_id = a.doctors_id) 
                AND EXISTS (SELECT 1 FROM {Tbl.doctor_physiotheraphy_trans} dt_ut WHERE dt_ut.doctors_id = a.doctors_id)
                THEN 'both'
                WHEN EXISTS (SELECT 1 FROM {Tbl.doctor_specialty_trans} dst_ut WHERE dst_ut.doctors_id = a.doctors_id)
                THEN 'doctor'
                WHEN EXISTS (SELECT 1 FROM {Tbl.doctor_physiotheraphy_trans} dt_ut WHERE dt_ut.doctors_id = a.doctors_id)
                THEN 'physiotherapy'
                ELSE NULL 
            END AS user_type,
            a.doctors_id,
            spec.specialty_type_ids AS specialty_type_ids_str,
            spec.specialty_types,
            physio_spec.physiotherapy_specialty_type_ids AS physiotherapy_specialty_type_ids_str,
            physio_spec.physiotherapy_specialty_types,
            a.consult_type_id,
            ct.constult_type,
            a.gu_id,
            a.doctor_name,
            a.img_name,
            a.experience,
            a.qulification,
            a.phone_no,
            a.emerceny_avail,
            a.house_no_and_name,
            a.street_name,
            a.area_name,
            a.city,
            a.state_id,
            a.country_id,
            a.postal_code,
            a.location_latitude,
            a.location_longitude,
            a.fees,
            a.about_description,
            a.doctor_times,
            lang.languages_ids,
            lang.languages_names,
            clinic.clinic_id,
            clinic.clinic_phone_no,
            clinic.clinic_location_latitude,
            clinic.clinic_location_longitude,
            clinic.clinic_house_no_and_name,
            clinic.clinic_street_name,
            clinic.clinic_area_name,
            clinic.clinic_city,
            clinic.main_city_id,
            clinic.main_city,
            clinic.clinic_direction_link,
            avail.available_times

        FROM {Tbl.doctors} AS a

        LEFT JOIN {Tbl.consult_type} AS ct
            ON ct.consult_type_id = a.consult_type_id

        OUTER APPLY (
            SELECT 
                STUFF((SELECT ',' + CAST(dl.languages_id AS VARCHAR(20))
                    FROM {Tbl.doctor_languages} dl
                    WHERE dl.doctors_id = a.doctors_id
                    FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS languages_ids,
                STUFF((SELECT ', ' + lm.languages_name
                    FROM {Tbl.doctor_languages} dl
                    INNER JOIN {Tbl.languages_mast} lm ON lm.languages_id = dl.languages_id
                    WHERE dl.doctors_id = a.doctors_id
                    FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS languages_names
        ) lang

        OUTER APPLY (
            SELECT 
                STUFF((SELECT ',' + CAST(dst.specialty_type_id AS VARCHAR(20))
                    FROM {Tbl.doctor_specialty_trans} dst
                    WHERE dst.doctors_id = a.doctors_id
                    FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS specialty_type_ids,
                STUFF((SELECT ', ' + b2.specialty_type
                    FROM {Tbl.doctor_specialty_trans} dst
                    INNER JOIN {Tbl.doctors_specialty_type} b2 ON b2.specialty_type_id = dst.specialty_type_id
                    WHERE dst.doctors_id = a.doctors_id
                    FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS specialty_types
        ) spec

        OUTER APPLY (
            SELECT 
                STUFF((SELECT ',' + CAST(dt.physiotherapy_specialty_type_id AS VARCHAR(20))
                    FROM {Tbl.doctor_physiotheraphy_trans} dt
                    WHERE dt.doctors_id = a.doctors_id
                    FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS physiotherapy_specialty_type_ids,
                STUFF((SELECT ', ' + pt.specialty_type
                    FROM {Tbl.doctor_physiotheraphy_trans} dt
                    INNER JOIN {Tbl.physiotherapy_specialty_type_mast} pt
                        ON dt.physiotherapy_specialty_type_id = pt.physiotherapy_specialty_type_id
                    WHERE dt.doctors_id = a.doctors_id
                    FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS physiotherapy_specialty_types
        ) physio_spec

        OUTER APPLY (
            SELECT TOP 1 
                cm.clinic_id, cm.phone_no AS clinic_phone_no, cm.location_latitude AS clinic_location_latitude,
                cm.location_longitude AS clinic_location_longitude, cm.house_no_and_name AS clinic_house_no_and_name,
                cm.street_name AS clinic_street_name, cm.area_name AS clinic_area_name, cm.city AS clinic_city,
                cm.direction_link AS clinic_direction_link, city.city_id AS main_city_id, city.city AS main_city, x.map_type
            FROM (
                SELECT cd.doctors_id, cd.clinic_id, 'doctor' AS map_type FROM {Tbl.clinic_doctor} cd
                UNION ALL
                SELECT cp.doctors_id, cp.clinic_id, 'physiotherapy' AS map_type FROM {Tbl.clinic_physiotherapy} cp WHERE cp.is_active = 1
            ) x
            INNER JOIN {Tbl.clinic_master} cm ON cm.clinic_id = x.clinic_id
            LEFT JOIN {Tbl.city} city ON city.city_id = cm.main_city_id
            WHERE x.doctors_id = a.doctors_id 
              AND (@User_Type IS NULL OR @User_Type = '' OR (@User_Type = 'doctor' AND x.map_type = 'doctor') OR (@User_Type = 'physiotherapy' AND x.map_type = 'physiotherapy') OR (@User_Type = 'both'))
            ORDER BY CASE WHEN x.map_type = 'doctor' THEN 0 ELSE 1 END, cm.clinic_id
        ) clinic

        OUTER APPLY (
            SELECT STUFF((
                SELECT ' | ' + d_outer.day_type + ': ' + STUFF((
                    SELECT ' & ' + 
                        FORMAT(CAST(MIN(sl.slot_time) AS DATETIME), 'hh:mm tt') + ' - ' +
                        FORMAT(DATEADD(MINUTE, 30, CAST(MAX(sl.slot_time) AS DATETIME)), 'hh:mm tt')
                    FROM (
                        SELECT ctInner.consultation_time AS slot_time,
                            DATEADD(MINUTE, -30 * ROW_NUMBER() OVER (ORDER BY ctInner.consultation_time), ctInner.consultation_time) AS grp
                        FROM {Tbl.doctor_day_time} ddtInner
                        INNER JOIN {Tbl.consultation_timings} ctInner ON ctInner.consultation_timings_id = ddtInner.consultation_timings_id
                        WHERE ddtInner.available_id = da_outer.available_id AND ddtInner.is_active = 1
                    ) sl
                    GROUP BY sl.grp
                    FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'), 1, 3, '')
                FROM {Tbl.doctor_available} da_outer
                INNER JOIN {Tbl.days} d_outer ON d_outer.day_id = da_outer.day_id
                WHERE da_outer.doctors_id = a.doctors_id AND da_outer.is_active = 1
                  AND ( @consult_type_id = 0 OR da_outer.consult_type_id = @consult_type_id )
                FOR XML PATH(''), TYPE
            ).value('.', 'NVARCHAR(MAX)'), 1, 3, '') AS available_times
        ) avail

        WHERE a.is_active = 1
        AND (ISNULL(@consult_type_id, 0) = 0 OR a.consult_type_id = @consult_type_id)
        AND ( @doctors_id = 0 OR a.doctors_id = @doctors_id )
        AND (@doctor_name IS NULL OR @doctor_name = '' OR a.doctor_name LIKE '%' + @doctor_name + '%')
        AND (ISNULL(@main_city_id, 0) = 0 OR clinic.main_city_id = @main_city_id)
        AND (@area_name IS NULL OR @area_name = '' OR clinic.clinic_area_name LIKE '%' + @area_name + '%')
        AND (ISNULL(@specialty_type_id, 0) = 0 OR EXISTS (
            SELECT 1 FROM {Tbl.doctor_specialty_trans} dst2
            WHERE dst2.doctors_id = a.doctors_id AND dst2.specialty_type_id = @specialty_type_id
        ))
        AND (ISNULL(@physiotherapy_specialty_type_id, 0) = 0 OR EXISTS (
            SELECT 1 FROM {Tbl.doctor_physiotheraphy_trans} pt2
            WHERE pt2.doctors_id = a.doctors_id AND pt2.physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id
        ))
        AND EXISTS (
            SELECT 1
            FROM {Tbl.doctor_available} da_check
            INNER JOIN {Tbl.doctor_day_time} ddt_check ON ddt_check.available_id = da_check.available_id
            WHERE da_check.doctors_id = a.doctors_id
              AND da_check.is_active = 1
              AND ddt_check.is_active = 1
              AND ( @consult_type_id = 0 OR da_check.consult_type_id = @consult_type_id )
        )
                

ORDER BY
    LTRIM(RTRIM(
        CASE
            WHEN a.doctor_name LIKE 'Dr.%'
                THEN SUBSTRING(a.doctor_name, 4, LEN(a.doctor_name))
            ELSE a.doctor_name
        END
    )) ASC;;";
        }
        #endregion

    }

    public class AddUpdateLanguagesReqDTO
    {
        public int languages_id { get; set; }
        public string languages_name { get; set; }
        public DateTime? created_datetime { get; set; }
        public bool is_active { get; set; }
        public int priority { get; set; }
        public List<PriorityItemDTO>? priority_items { get; set; }

        internal static string select_Languages()
        {
            return $@"SELECT languages_id, languages_name, is_active, priority
          FROM {Tbl.languages_mast} 
          WHERE is_active = 1 and @languages_id = 0 or languages_id = @languages_id  
          order by priority asc ";
        }
        internal static string insert_languages()
        {
            return $@"INSERT INTO {Tbl.languages_mast} (languages_name, created_datetime, is_active, priority)
                  VALUES (@languages_name, getdate(), @is_active, (SELECT ISNULL(MAX(priority), 0) + 1 from {Tbl.languages_mast}))";
        }

        internal static string update_languages()
        {
            return $@"UPDATE {Tbl.languages_mast} 
                      SET
                        languages_name   = @languages_name,
                        is_active        = @is_active
                      WHERE languages_id = @languages_id";
        }
        internal static string priority_reset()
        {
            return $@"
            UPDATE {Tbl.languages_mast}
            SET priority = priority + 1
            WHERE is_active = 1;";
        }

        internal static string update_priority()
        {
            return $@"UPDATE {Tbl.languages_mast} 
              SET priority = @priority 
              WHERE languages_id = @languages_id";
        }
    }
    public class PriorityItemDTO
    {
        public int languages_id { get; set; }
        public int priority { get; set; }
    }

    public class doctor_languages_ReqDTO
    {
        public long doctor_languages_id { get; set; }
        public long doctors_id { get; set; }
        public int languages_id { get; set; }
        public string? languages_name { get; set; }
        public bool? is_active { get; set; }

        #region Query


        internal static string Doctor_languages_insert()
        {
            return $@"INSERT INTO {Tbl.doctor_languages}(doctors_id, languages_id)
              VALUES(@doctors_id, @languages_id)";
        }

        internal static string Doctor_languages_delete_by_doctor()
        {
            return $@"DELETE FROM {Tbl.doctor_languages} 
              WHERE doctors_id = @doctors_id";
        }

        internal static string Doctor_languages_select()
        {
            return $@"
        SELECT 
            dl.languages_id,
            lm.languages_name
        FROM {Tbl.doctor_languages} dl
        INNER JOIN {Tbl.languages_mast} lm
            ON lm.languages_id = dl.languages_id
        WHERE dl.doctors_id = @doctors_id
          AND lm.is_active = 1;";
        }

        #endregion

    }


    public class DoctorSpecialtyFeeDTO
    {
        public long doctor_specialty_trans_id { get; set; }
        public int? specialty_type_id { get; set; }
        public string? specialty_type { get; set; }
        public decimal? clinic_fee { get; set; }
        public decimal? online_fee { get; set; }


        internal static string DeleteDoctorSpecialtiesQuery()
        {
            return $@"
            DELETE FROM {Tbl.doctor_specialty_trans}
            WHERE doctors_id = @doctors_id;";
        }

        internal static string InsertDoctorSpecialtyQuery()
        {
            return $@"
            INSERT INTO {Tbl.doctor_specialty_trans}
            (doctors_id, specialty_type_id, online_fee, clinic_fee)
            VALUES (@doctors_id, @specialty_type_id, @online_fee, @clinic_fee);
            SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
        }


        internal static string GetDoctorSpecialtiesWithFeesQuery()
        {
            return $@"
            SELECT 
                dst.doctor_specialty_trans_id,
                dst.specialty_type_id,
                stm.specialty_type,
                dst.online_fee,
                dst.clinic_fee
            FROM {Tbl.doctor_specialty_trans} dst
            INNER JOIN {Tbl.doctors_specialty_type} stm
                ON dst.specialty_type_id = stm.specialty_type_id
            WHERE dst.doctors_id = @doctors_id
            ORDER BY stm.specialty_type;";
        }
    }
    public class DoctorSpecialtyTransDTO
    {
        public long? doctor_specialty_trans_id { get; set; }
        public long? doctors_id { get; set; }
        public long? specialty_type_id { get; set; }

        internal static string InsertDoctorSpecialtyTransQuery()
        {
            return $@"
        INSERT INTO {Tbl.doctor_specialty_trans}
        (doctors_id, specialty_type_id)
        VALUES (@doctors_id, @specialty_type_id);
        SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
        }

        internal static string HardDeleteDoctorSpecialtyTransQuery()
        {
            return $@"
        DELETE FROM {Tbl.doctor_specialty_trans}
        WHERE doctors_id = @doctors_id;";
        }
    }


    public class PhysiotherapySpecialtyFeeDTO
    {
        public long doctor_physiotheraphy_trans_id { get; set; }
        public long physiotherapy_specialty_type_id { get; set; }
        public string? specialty_type { get; set; }
        public decimal? clinic_fee { get; set; }
        public decimal? home_fee { get; set; }


        internal static string HardDeletePhyTransQuery()
        {
            return $@"
        DELETE FROM {Tbl.doctor_physiotheraphy_trans}
        WHERE doctors_id = @doctors_id;";
        }


        internal static string InsertPhyTransWithFeesQuery()
        {
            return $@"
        INSERT INTO {Tbl.doctor_physiotheraphy_trans}
        (doctors_id, physiotherapy_specialty_type_id, clinic_fee, home_fee)
        VALUES (@doctors_id, @physiotherapy_specialty_type_id, @clinic_fee, @home_fee);
        SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
        }


        internal static string GetDoctorPhysiotherapySpecialtiesWithFeesQuery()
        {
            return $@"
        SELECT 
            dpt.doctor_physiotheraphy_trans_id,
            psm.physiotherapy_specialty_type_id,
            psm.specialty_type,
            dpt.clinic_fee,
            dpt.home_fee
        FROM {Tbl.doctor_physiotheraphy_trans} dpt
        INNER JOIN {Tbl.physiotherapy_specialty_type_mast} psm
            ON dpt.physiotherapy_specialty_type_id = psm.physiotherapy_specialty_type_id
            AND psm.is_active = 1
        WHERE dpt.doctors_id = @doctors_id";
        }
    }
    public class PhysiotherapySpecialtyTransDTO
    {
        public long? doctor_physiotheraphy_trans_id { get; set; }
        public long? doctors_id { get; set; }
        public long? physiotherapy_specialty_type_id { get; set; }

        internal static string HardDeletePhysiotherapySpecialtiesQuery()
        {
            return $@"
        DELETE FROM {Tbl.doctor_physiotheraphy_trans}
        WHERE doctors_id = @doctors_id;";
        }
    }


    public class DoctorAvailableReqDTO
    {
        public long available_id { get; set; }
        public long physiotherapy_available_id { get; set; }
        public long doctors_id { get; set; }
        public int day_id { get; set; }
        public string day_type { get; set; }
        public bool is_active { get; set; }
        public List<DoctorDayTimeReqDTO> doctorDayTimeList { get; set; }


        #region Query
        internal static string doctor_available_insert()
        {
            return $@"INSERT INTO {Tbl.doctor_available}
                    (doctors_id, day_id)
                    VALUES(@doctors_id, @day_id);";
        }

        internal static string physiotherapy_available_insert()
        {
            return $@"INSERT INTO {Tbl.physiotheraphy_available}
                    (doctors_id, day_id)
                    VALUES(@doctors_id, @day_id);";
        }

        internal static string doctor_available_update()
        {
            return $@"UPDATE {Tbl.doctor_available}
                    SET doctors_id = @doctors_id, day_id = @day_id, is_active = @is_active
                    WHERE available_id = @available_id;";
        }
        internal static string physiotherapy_available_update()
        {
            return $@"UPDATE {Tbl.physiotheraphy_available}
                    SET doctors_id = @doctors_id, day_id = @day_id, is_active = @is_active
                    WHERE physiotherapy_available_id = @physiotherapy_available_id;";
        }

        internal static string doctor_available_select()
        {
            return $@"SELECT available_id,
                    doctors_id,
                     a.day_id,
					b.day_type,
                    a.is_active
                    FROM {Tbl.doctor_available} AS a
					LEFT JOIN {Tbl.days} AS b
					ON a.day_id = b.day_id
                    WHERE (@available_id = 0 OR available_id = @available_id)
                    AND (@doctors_id = 0 OR doctors_id = @doctors_id)
                    AND (@day_id = 0 OR a.day_id = @day_id);";
        }
        internal static string physiotherapy_available_select()
        {
            return $@"SELECT physiotherapy_available_id,
                    doctors_id,
                     a.day_id,
					b.day_type,
                    a.is_active
                    FROM {Tbl.physiotheraphy_available} AS a
					LEFT JOIN {Tbl.days} AS b
					ON a.day_id = b.day_id
                    WHERE (@physiotherapy_available_id = 0 OR physiotherapy_available_id = @physiotherapy_available_id)
                    AND (@doctors_id = 0 OR doctors_id = @doctors_id)
                    AND (@day_id = 0 OR a.day_id = @day_id);";
        }

        #endregion
    }


    public class GetSpecialityType_SPReqDTO
    {
        public long specialty_type_id { get; set; }
        public Guid? gu_id { get; set; }
        public string specialty_type { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }

        public int offset => (pageNumber - 1) * pageSize;

        #region Query
        internal static string doctors_specialty_type_select(GetSpecialityType_SPReqDTO obj)
        {
            string condition = $@"
                            (@specialty_type_id = 0 OR dst.specialty_type_id = @specialty_type_id)
                            AND dst.is_active = 1
                            AND d.is_active = 1
                            AND (@gu_id IS NULL OR dst.gu_id = @gu_id)
                            AND (@specialty_type IS NULL OR @specialty_type = ''
                                OR dst.specialty_type LIKE '%' + @specialty_type + '%')";

            string query = $@"
                            SELECT COUNT(DISTINCT dst.specialty_type_id) AS totalRecord
                            FROM {Tbl.doctors_specialty_type} dst
                            INNER JOIN {Tbl.doctor_specialty_trans} dt
                                ON dst.specialty_type_id = dt.specialty_type_id
                            INNER JOIN {Tbl.doctors} d
                                ON d.doctors_id = dt.doctors_id
                            WHERE {condition};

                            SELECT DISTINCT
                                dst.specialty_type_id,
                                dst.gu_id,
                                dst.specialty_type,
                                dst.img_name,
                                dst.priority
                            FROM {Tbl.doctors_specialty_type} dst
                            INNER JOIN {Tbl.doctor_specialty_trans} dt
                                ON dst.specialty_type_id = dt.specialty_type_id
                            INNER JOIN {Tbl.doctors} d
                                ON d.doctors_id = dt.doctors_id
                            WHERE {condition}
                            ORDER BY dst.priority, dst.specialty_type_id";

            return query += (obj.pageSize == 0)
                ? ";"
                : " OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";
        }
        #endregion
    }

    public class DoctorDayTimeReqDTO
    {
        public long? day_time_id { get; set; }
        public long? physiotherapy_day_time_id { get; set; }
        public long? available_id { get; set; }
        public long? physiotherapy_available_id { get; set; }
        public long consultation_timings_id { get; set; }
        public TimeSpan? consultation_time { get; set; }
        public bool is_active { get; set; }

        #region Query
        internal static string doctor_day_time_insert()
        {
            return $@"INSERT INTO {Tbl.doctor_day_time}
                    (available_id, consultation_timings_id)
                    VALUES(@available_id, @consultation_timings_id)";
        }

        internal static string physiotherapy_day_time_insert()
        {
            return $@"INSERT INTO {Tbl.physiotherapy_day_time}
                    (physiotherapy_available_id, consultation_timings_id)
                    VALUES(@physiotherapy_available_id, @consultation_timings_id)";
        }

        internal static string doctor_day_time_update()
        {
            return $@"UPDATE {Tbl.doctor_day_time}
                    SET available_id = @available_id, consultation_timings_id = @consultation_timings_id , is_active = @is_active
                    WHERE day_time_id = @day_time_id;";
        }


        internal static string physiotherapy_day_time_update()
        {
            return $@"UPDATE {Tbl.physiotherapy_day_time}
                    SET physiotherapy_available_id = @physiotherapy_available_id, consultation_timings_id = @consultation_timings_id , is_active = @is_active
                    WHERE physiotherapy_day_time_id = @physiotherapy_day_time_id;";
        }

        internal static string doctor_day_time_select()
        {
            return $@"SELECT day_time_id,
                    available_id,
                    a.consultation_timings_id,consultation_time,
                    a.is_active
                    FROM {Tbl.doctor_day_time} AS a
					LEFT JOIN {Tbl.consultation_timings} AS b
					ON a.consultation_timings_id=b.consultation_timings_id
                    WHERE @available_id = 0 OR available_id = @available_id;";
        }

        internal static string physiotherapy_day_time_select()
        {
            return $@"SELECT physiotherapy_day_time_id,
                    physiotherapy_available_id,
                    a.consultation_timings_id,consultation_time,
                    a.is_active
                    FROM {Tbl.physiotherapy_day_time} AS a
					LEFT JOIN {Tbl.consultation_timings} AS b
					ON a.consultation_timings_id=b.consultation_timings_id
                    WHERE @physiotherapy_available_id = 0 OR a.physiotherapy_available_id = @physiotherapy_available_id;";
        }

        #endregion
    }



    public class AddSpecialityTypeReqDTO
    {
        public long? specialty_type_id { get; set; }
        public Guid gu_id { get; set; }

        public string specialty_type { get; set; }

        public long? priority { get; set; }

        public long? created_by { get; set; }

        public DateTime? created_datetime { get; set; }

        public DateTime? deleted_datetime { get; set; }

        public bool? is_active { get; set; } = true;

        public IFormFile? img_name { get; set; }

        //public long specialty_type_id { get; set; }
        //public Guid gu_id { get; set; }
        //public string speciality_type { get; set; }
        //public long prority { get; set; }

        #region Query
        internal static string tbl_doctors_specialty_type_insert()
        {
            return $@"
                    Insert Into {Tbl.doctors_specialty_type}
                        (gu_id,specialty_type, is_active,created_datetime,created_by, priority)
                      VALUES
                    (
                        @gu_id,
                        @specialty_type,
                        @is_active,
                        GETDATE(),
                        @created_by,
                        ISNULL((SELECT MAX(priority) + 1 FROM {Tbl.doctors_specialty_type}), 1)
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";

            //string query = $@"INSERT INTO {Tbl.doctors_specialty_type} (specialty_type,priority,created_datetime,is_active)
            //                VALUES('{obj.speciality_type}',{obj.prority},GETDATE(),DEFAULT);";
            //return query;
        }

        internal static string tbl_doctors_specialty_type_Update()
        {
            return $@"
                    UPDATE {Tbl.doctors_specialty_type}
                    SET
                        specialty_type = @specialty_type,
                        is_active = @is_active
                    WHERE specialty_type_id = @specialty_type_id";

            //string query = $@"UPDATE {Tbl.doctors_specialty_type} SET specialty_type = '{obj.speciality_type}', priority={obj.prority} 
            //                    WHERE specialty_type_id={obj.specialty_type_id};";
            //return query;
        }

        public static string tbl_doctors_specialty_type_get_guid()
        {
            return $@"
                    SELECT gu_id
                    FROM {Tbl.doctors_specialty_type}
                    WHERE specialty_type_id = @specialty_type_id";
        }

        public static string tbl_doctors_specialty_type_img_insert()
        {
            return $@"UPDATE {Tbl.doctors_specialty_type}
                    SET img_name = @File_path
                    WHERE  specialty_type_id = @specialty_type_id";
        }

        internal static string tbl_doctors_specialty_type_select(string specialty_type)
        {

            string query = $@"SELECT 
                            specialty_type_id,
                            gu_id,
                            specialty_type,
                            img_name,
                            priority,
                            is_active
                        FROM {Tbl.doctors_specialty_type}
                        WHERE is_active = 1";

            if (!string.IsNullOrWhiteSpace(specialty_type))
            {
                query += $" AND specialty_type LIKE '%{specialty_type}%'";
            }

            query += " ORDER BY priority ASC;";

            return query;
            //string query = $"SELECT specialty_type_id,gu_id,specialty_type,img_name,priority FROM {Tbl.doctors_specialty_type} where is_active=1";
            //if (speciality_type != null && speciality_type != "")
            //{
            //    query += $" and specialty_type like'%{speciality_type}%';";
            //}
            //return query;
        }
        internal static string tbl_doctors_specialty_type_delete(long speciality_type_id)
        {
            string query = $@"UPDATE {Tbl.doctors_specialty_type} SET is_active=0,deleted_datetime=GETDATE()
                            WHERE specialty_type_id={speciality_type_id};";
            return query;
        }

        #endregion

    }

    //doctor UpdateDoctorSpecialtyTypePriorityReqDTO

    public class UpdateDoctorSpecialtyTypePriorityReqDTO
    {
        public List<DocterPriorityItem> items { get; set; }
        public long? created_by { get; set; }

        public class DocterPriorityItem
        {
            public long specialty_type_id { get; set; }
            public long priority { get; set; }
        }
        #region Query

        // temp set to avoid unique clash (optional but safest)
        internal static string temp_priority_reset()
        {
            return $@"
            UPDATE {Tbl.doctors_specialty_type}
            SET priority = priority + 30
            WHERE is_active = 1;";
        }

        internal static string priority_update()
        {
            return $@"
            UPDATE {Tbl.doctors_specialty_type}
            SET priority = @priority,
                created_by = ISNULL(@created_by, created_by),
                created_datetime = GETDATE()
            WHERE specialty_type_id = @specialty_type_id
              AND is_active = 1;";
        }

        #endregion

    }

    public class GetAvailableDoctorListReqDTO
    {
        public string? doctor_type { get; set; }
        public long doctors_id { get; set; }
        public long? specialty_type_id { get; set; }
        public long? physiotherapy_specialty_type_id { get; set; }

        public string? specialty_type_ids_str { get; set; }
        public string? specialty_types { get; set; }
        public string? physiotherapy_specialty_type_ids_str { get; set; }
        public string? physiotherapy_specialty_types { get; set; }

        public string? doctor_name { get; set; }
        public bool? is_available_at_clinic { get; set; }
        public string? phone_no { get; set; }
        public long main_city_id { get; set; }
        public string? main_city { get; set; }
        public bool? is_available_on_call { get; set; }
        public bool? is_active { get; set; }
        public string consult_type { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;


        #region Query
        internal static string doctors_specialty_type_select()
        {
            return $@"
        SET NOCOUNT ON;

        SELECT a.doctors_id
        INTO #FilteredDoctors
        FROM {Tbl.doctors} AS a
        WHERE
            (@doctors_id = 0 OR a.doctors_id = @doctors_id)

        AND (@doctor_name IS NULL OR @doctor_name = ''
             OR a.doctor_name LIKE '%' + @doctor_name + '%')

        AND (@phone_no IS NULL OR @phone_no = ''
             OR a.phone_no LIKE '%' + @phone_no + '%')

        AND (@is_available_at_clinic IS NULL
             OR a.is_available_at_clinic = @is_available_at_clinic)

        AND (@is_available_on_call IS NULL
             OR a.is_available_on_call = @is_available_on_call)

        AND (@is_active IS NULL
             OR a.is_active = @is_active)

        AND (
            @specialty_type_id IS NULL
            OR EXISTS (
                SELECT 1 FROM {Tbl.doctor_specialty_trans} dst
                WHERE dst.doctors_id = a.doctors_id
                  AND dst.specialty_type_id = @specialty_type_id
            )
        )

        AND (
            @specialty_type_ids_str IS NULL OR @specialty_type_ids_str = ''
            OR EXISTS (
                SELECT 1 FROM {Tbl.doctor_specialty_trans} dst_m
                WHERE dst_m.doctors_id = a.doctors_id
                  AND dst_m.specialty_type_id IN (
                      SELECT TRY_CAST(value AS BIGINT)
                      FROM STRING_SPLIT(@specialty_type_ids_str, ',')
                  )
            )
        )

        AND (
            @physiotherapy_specialty_type_id IS NULL
            OR EXISTS (
                SELECT 1 FROM {Tbl.doctor_physiotheraphy_trans} dt
                WHERE dt.doctors_id = a.doctors_id
                  AND dt.physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id
            )
        )

        AND (
            @physiotherapy_specialty_type_ids_str IS NULL OR @physiotherapy_specialty_type_ids_str = ''
            OR EXISTS (
                SELECT 1 FROM {Tbl.doctor_physiotheraphy_trans} dt_m
                WHERE dt_m.doctors_id = a.doctors_id
                  AND dt_m.physiotherapy_specialty_type_id IN (
                      SELECT TRY_CAST(value AS BIGINT)
                      FROM STRING_SPLIT(@physiotherapy_specialty_type_ids_str, ',')
                  )
            )
        )

        AND (
            @doctor_type IS NULL OR @doctor_type = ''
            OR (
                LOWER(@doctor_type) = 'doctor'
                AND EXISTS (
                    SELECT 1 FROM {Tbl.doctor_specialty_trans} dst_t
                    WHERE dst_t.doctors_id = a.doctors_id
                )
            )
            OR (
                LOWER(@doctor_type) = 'physiotherapy'
                AND EXISTS (
                    SELECT 1 FROM {Tbl.doctor_physiotheraphy_trans} dt_t
                    WHERE dt_t.doctors_id = a.doctors_id
                )
            )
        )

        AND (
            @main_city IS NULL OR @main_city = ''
            OR a.city LIKE '%' + @main_city + '%'
            OR EXISTS (
                SELECT 1
                FROM {Tbl.clinic_doctor} c5
                INNER JOIN {Tbl.clinic_master} d5 ON d5.clinic_id = c5.clinic_id
                INNER JOIN {Tbl.city}          e5 ON e5.city_id   = d5.main_city_id
                WHERE c5.doctors_id = a.doctors_id
                  AND e5.city LIKE '%' + @main_city + '%'
            )
        )

        AND (
            @main_city_id = 0
            OR EXISTS (
                SELECT 1
                FROM {Tbl.clinic_doctor} c4
                INNER JOIN {Tbl.clinic_master} d4 ON d4.clinic_id = c4.clinic_id
                INNER JOIN {Tbl.city}          e4 ON e4.city_id   = d4.main_city_id
                WHERE c4.doctors_id = a.doctors_id
                  AND e4.city_id = @main_city_id
            )
        );

        SELECT COUNT(*) FROM #FilteredDoctors;

        SELECT
            a.doctors_id,
            a.doctor_name,
            a.phone_no,
            a.city,
            a.is_available_at_clinic,
            a.is_available_on_call,
            a.is_active,
            ct.constult_type AS consult_type,
            spec.specialty_type_ids        AS specialty_type_ids_str,
            spec.specialty_types,
            
            physio_spec.physiotherapy_specialty_type_ids AS physiotherapy_specialty_type_ids_str,
            physio_spec.physiotherapy_specialty_types

        FROM {Tbl.doctors} AS a
        INNER JOIN #FilteredDoctors fd ON fd.doctors_id = a.doctors_id
        LEFT JOIN {Tbl.consult_type} ct         
            ON ct.consult_type_id = a.consult_type_id
           AND ct.is_active = 1  

        OUTER APPLY (
            SELECT
                STUFF((
                    SELECT ',' + CAST(dst.specialty_type_id AS VARCHAR(20))
                    FROM {Tbl.doctor_specialty_trans} dst
                    WHERE dst.doctors_id = a.doctors_id
                    FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS specialty_type_ids,

                STUFF((
                    SELECT ', ' + b2.specialty_type
                    FROM {Tbl.doctor_specialty_trans} dst
                    INNER JOIN {Tbl.doctors_specialty_type} b2
                        ON b2.specialty_type_id = dst.specialty_type_id
                    WHERE dst.doctors_id = a.doctors_id
                    FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS specialty_types
        ) spec

        OUTER APPLY (
            SELECT
                STUFF((
                    SELECT ',' + CAST(dt.physiotherapy_specialty_type_id AS VARCHAR(20))
                    FROM {Tbl.doctor_physiotheraphy_trans} dt
                    WHERE dt.doctors_id = a.doctors_id
                    FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS physiotherapy_specialty_type_ids,

                STUFF((
                    SELECT ', ' + pt.specialty_type
                    FROM {Tbl.doctor_physiotheraphy_trans} dt
                    INNER JOIN {Tbl.physiotherapy_specialty_type_mast} pt
                        ON dt.physiotherapy_specialty_type_id = pt.physiotherapy_specialty_type_id
                    WHERE dt.doctors_id = a.doctors_id
                    FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS physiotherapy_specialty_types
        ) physio_spec

        ORDER BY a.doctors_id desc
        OFFSET @offset ROWS
        FETCH NEXT @pageSize ROWS ONLY;

        DROP TABLE #FilteredDoctors;";
        }
        #endregion
    }

    public class GetAvailableDoctorListResDTO
    {
        public long doctors_id { get; set; }
        public string doctor_name { get; set; }
        public bool is_available_at_clinic { get; set; }
        public bool is_available_on_call { get; set; }
        public bool is_active { get; set; }
    }


    public class GetEditDoctorDetails
    {
        public long doctors_id { get; set; }
        public string doctor_name { get; set; }
        public DateTime? date_of_birth { get; set; }
        public string gender { get; set; }
        public int? consult_type_id { get; set; }

        internal string specialty_type_ids { get; set; }
        internal string physiotherapy_specialty_type_ids { get; set; }

        public double? fees { get; set; }
        public string license_number { get; set; }
        public string qulification { get; set; }
        public double? experience { get; set; }
        public string phone_no { get; set; }
        public string doctor_times { get; set; }
        public string? email_id { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string? area_name { get; set; }
        public string? city { get; set; }
        public long? state_id { get; set; }
        public long? country_id { get; set; }
        public string postal_code { get; set; }

        public List<int>? languages { get; set; }

        public string? about_description { get; set; }
        public string img_name { get; set; }
        public bool is_available_at_clinic { get; set; }
        public bool is_available_on_call { get; set; }
        public bool emerceny_avail { get; set; }
        public bool is_active { get; set; }

        public List<DoctorSpecialtyFeeDTO>? doctor_specialties_fees { get; set; }
        public List<PhysiotherapySpecialtyFeeDTO>? physiotherapy_specialties_fees { get; set; }

        #region Query
        internal static string Edit_doctors_select()
        {
            return $@"
                    SELECT 
                        a.doctors_id,
                        a.doctor_name,
                        a.date_of_birth,
                        a.gender,
                        a.fees,
                        a.license_number,
                        a.qulification,
                        a.experience,
                        a.phone_no,
                        a.email_id,
                        a.house_no_and_name,
                        a.street_name,
                        a.area_name,
                        a.city,
                        a.state_id,
                        a.country_id,
                        a.postal_code,
                        a.img_name,
                        a.about_description,
                        a.is_available_at_clinic,
                        a.is_available_on_call,
                        a.emerceny_avail,
                        a.is_active,
                        a.doctor_times,
                        a.consult_type_id
                    FROM {Tbl.doctors} AS a
                    WHERE a.doctors_id = @doctor_id;

                   SELECT 
                        dst.specialty_type_id,
                        st.specialty_type,       
                        ISNULL(dst.clinic_fee, 0) AS clinic_fee,
                        ISNULL(dst.online_fee, 0) AS online_fee
                    FROM {Tbl.doctor_specialty_trans} dst
                    INNER JOIN {Tbl.doctors_specialty_type} st 
                    ON st.specialty_type_id = dst.specialty_type_id  
                    WHERE dst.doctors_id = @doctor_id;

                    SELECT 
                        dpt.physiotherapy_specialty_type_id,
                        pst.specialty_type,          
                        ISNULL(dpt.clinic_fee, 0) AS clinic_fee,
                        ISNULL(dpt.home_fee, 0) AS home_fee
                    FROM {Tbl.doctor_physiotheraphy_trans} dpt
                    INNER JOIN {Tbl.physiotherapy_specialty_type_mast} pst
                    ON pst.physiotherapy_specialty_type_id = dpt.physiotherapy_specialty_type_id
                    WHERE dpt.doctors_id = @doctor_id; ";
        }

        #endregion

    }

    public class GetDoctorCurrentAvailableListResDTO
    {
        public int day_id { get; set; }
        public string day_type { get; set; }
        public long? available_id { get; set; }
        public int? consult_type_id { get; set; }
        public long? physiotherapy_available_id { get; set; }
        public List<GetDoctorCurrentAvailableTimingListResDTO> getDoctorTimingListResDTOs { get; set; }
        public List<GetPhysiotherapyTimingListResDTO> getPhysiotherapyTimingListResDTOs { get; set; }
    }

    public class GetDoctorCurrentAvailableTimingListResDTO
    {
        public long? available_id { get; set; }
        public long? day_time_id { get; set; }
        public long? consultation_timings_id { get; set; }
        public TimeSpan? consultation_time { get; set; }
        public long? clinic_id { get; set; }
    }

    public class GetPhysiotherapyTimingListResDTO
    {
        public long? physiotherapy_available_id { get; set; }
        public long? physiotherapy_day_time_id { get; set; }
        public long consultation_timings_id { get; set; }
        public TimeSpan? consultation_time { get; set; }
        public long? clinic_id { get; set; }
    }
    //public class GetDoctorCurrentAvailableListReqDTO
    //{
    //    public int consult_type_id { get; set;}
    //    public long doctors_id { get; set; }
    //    public int? day_id {  get; set; }
    //    public long? available_id { get; set;}

    //    public long? clinic_id { get; set;}

    //    #region Query
    //    internal static string days_select()
    //    {
    //        return $@"SELECT a.day_id,
    //                    a.day_type, 
    //                    b.available_id,
    //                    b.consult_type_id
    //                    FROM {Tbl.days} AS a
    //                    LEFT JOIN {Tbl.doctor_available} AS b
    //                    ON a.day_id = b.day_id AND (b.consult_type_id = @consult_type_id AND b.doctors_id = @doctors_id AND b.is_active = 1)
    //                    WHERE (@day_id is null OR a.day_id = @day_id);";
    //    }

    //    internal static string consultation_timings_select()    
    //    {
    //        return $@"select b.available_id,
    //                b.day_time_id,
    //                a.consultation_timings_id,
    //                a.consultation_time,
    //                b.clinic_id 
    //                from {Tbl.consultation_timings} as a
    //                left join {Tbl.doctor_day_time} as b
    //                on a.consultation_timings_id = b.consultation_timings_id and (b.is_active = 1 and( @clinic_id IS NULL OR  b.clinic_id = @clinic_id) and b.available_id = @available_id)  
    //                where a.is_active = 1 and a.priority_for_doctor_consulting is not null
    //                order by priority_for_doctor_consulting ;";
    //    }

    //    #endregion
    //}
    public class GetDoctorCurrentAvailableListReqDTO
    {
        public int consult_type_id { get; set; }
        public long doctors_id { get; set; }
        public int? day_id { get; set; }
        public long? available_id { get; set; }
        public long? physiotherapy_available_id { get; set; }
        public long? clinic_id { get; set; }

        #region Query   

        internal static string days_select()
        {
            return $@"SELECT 
            a.day_id,
            a.day_type, 
            b.available_id,
            b.consult_type_id,
            c.physiotherapy_available_id,
            c.consult_type_id 
        FROM {Tbl.days} AS a
        LEFT JOIN {Tbl.doctor_available} AS b
            ON a.day_id = b.day_id 
            AND b.consult_type_id = @consult_type_id 
            AND b.doctors_id = @doctors_id 
            AND b.is_active = 1
        LEFT JOIN {Tbl.physiotheraphy_available} AS c
            ON a.day_id = c.day_id 
            AND c.consult_type_id = @consult_type_id 
            AND c.doctors_id = @doctors_id 
            AND c.is_active = 1
        WHERE a.is_active = 1
            AND (@day_id IS NULL OR a.day_id = @day_id);";
        }

        internal static string consultation_timings_select()
        {
            return $@"SELECT 
            b.available_id,
            b.day_time_id,
            a.consultation_timings_id,
            a.consultation_time,
            b.clinic_id 
        FROM {Tbl.consultation_timings} AS a
        LEFT JOIN {Tbl.doctor_day_time} AS b
            ON a.consultation_timings_id = b.consultation_timings_id 
            AND b.is_active = 1 
            AND (@clinic_id IS NULL OR b.clinic_id = @clinic_id) 
                    AND b.available_id = @available_id  
        WHERE a.is_active = 1 
            AND a.priority_for_doctor_consulting IS NOT NULL
        ORDER BY a.priority_for_doctor_consulting;";
        }

        internal static string physiotherapy_timings_select()
        {
            return $@"SELECT 
            b.physiotherapy_available_id,
            b.physiotherapy_day_time_id,
            a.consultation_timings_id,
            a.consultation_time,
            b.clinic_id
        FROM {Tbl.consultation_timings} AS a
        LEFT JOIN {Tbl.physiotherapy_day_time} AS b
            ON a.consultation_timings_id = b.consultation_timings_id 
            AND b.is_active = 1 
            AND (@clinic_id IS NULL OR b.clinic_id = @clinic_id) 
                    AND b.physiotherapy_available_id = @physiotherapy_available_id
        WHERE a.is_active = 1 
            AND a.priority_for_doctor_consulting IS NOT NULL
        ORDER BY a.priority_for_doctor_consulting;";
        }

        #endregion
    }
    public class UpdateDoctorAvailableTimeReqDTO
    {
        public long? available_id { get; set; }
        public long? physiotherapy_available_id { get; set; }
        [Required]
        public int? consult_type_id { get; set; }
        public long? doctors_id { get; set; }
        public long? clinic_id { get; set; }
        public long? day_time_id { get; set; }
        public long? physiotherapy_day_time_id { get; set; }
        [Required]
        public int? day_id { get; set; }
        [Required]
        public long? consultation_timings_id { get; set; }
        public bool is_active { get; set; }
        public DateTime? booking_datetime { get; set; }
        public string day_type { get; set; }

        public bool IsPhysio => consult_type_id == 3 || consult_type_id == 4;

        #region Doctor Queries
        internal static string doctor_available_select()
        {
            return $@"SELECT available_id 
           FROM {Tbl.doctor_available}
           WHERE doctors_id = @doctors_id 
             AND day_id = @day_id 
             AND consult_type_id = @consult_type_id";
        }

        internal static string doctor_available_insert()
        {
            return $@"INSERT INTO {Tbl.doctor_available} 
               (doctors_id, day_id, consult_type_id)
           VALUES(@doctors_id, @day_id, @consult_type_id)";
        }

        internal static string doctor_available_update()
        {
            return $@"UPDATE {Tbl.doctor_available} 
           SET is_active = 1
           WHERE available_id = @available_id";
        }

        internal static string doctor_day_time_update()
        {
            return $@"UPDATE {Tbl.doctor_day_time}
           SET available_id = @available_id, 
               consultation_timings_id = @consultation_timings_id,
               clinic_id = @clinic_id, 
               is_active = @is_active
           WHERE (day_time_id = @day_time_id)
              OR (available_id = @available_id 
                  AND consultation_timings_id = @consultation_timings_id)";
        }

        internal static string doctor_day_time_insert()
        {
            return $@"INSERT INTO {Tbl.doctor_day_time} 
               (available_id, consultation_timings_id, clinic_id, is_active)
           VALUES(@available_id, @consultation_timings_id, @clinic_id, 1)";
        }
        #endregion

        #region Physio Queries
        internal static string physio_available_select()
        {
            return $@"SELECT physiotherapy_available_id 
           FROM {Tbl.physiotheraphy_available}
           WHERE doctors_id = @doctors_id 
             AND day_id = @day_id 
             AND consult_type_id = @consult_type_id";
        }

        internal static string physio_available_insert()
        {
            return $@"INSERT INTO {Tbl.physiotheraphy_available} 
               (doctors_id, day_id, consult_type_id)
           VALUES(@doctors_id, @day_id, @consult_type_id)";
        }

        internal static string physio_available_update()
        {
            return $@"UPDATE {Tbl.physiotheraphy_available} 
           SET is_active = 1
           WHERE physiotherapy_available_id = @physiotherapy_available_id";

        }
        internal static string physio_day_time_update()
        {
            return $@"UPDATE {Tbl.physiotherapy_day_time}
           SET physiotherapy_available_id = @physiotherapy_available_id, 
               consultation_timings_id = @consultation_timings_id,
               clinic_id = @clinic_id, 
               is_active = @is_active
           WHERE (physiotherapy_day_time_id = @physiotherapy_day_time_id)
              OR (physiotherapy_available_id = @physiotherapy_available_id 
                  AND consultation_timings_id = @consultation_timings_id)";
        }


        internal static string physio_day_time_insert()
        {
            return $@"INSERT INTO {Tbl.physiotherapy_day_time} 
               (physiotherapy_available_id, consultation_timings_id, clinic_id, is_active)
           VALUES(@physiotherapy_available_id, @consultation_timings_id, @clinic_id, 1)";
        }

        internal static string physio_booking_select()
        {
            return $@"SELECT consult_type_id 
           FROM {Tbl.physiotheraphy_booking}
           WHERE CAST(booking_datetime AS DATE) = CAST(@booking_datetime AS DATE)
             AND consultation_timings_id = @consultation_timings_id
             AND consult_type_id = @consult_type_id
             AND booking_status = 'booking'
             AND is_active = 1";
        }
        #endregion

        #region Shared Queries
        internal static string days_select()
        {
            return $@"SELECT day_type 
           FROM {Tbl.days} 
           WHERE day_id = @day_id";
        }

        internal static string consultation_bookings_select()
        {
            return $@"SELECT consult_type_id 
           FROM {Tbl.consultation_bookings}
           WHERE CAST(booking_datetime AS DATE) = CAST(@booking_datetime AS DATE)
             AND consultation_timings_id = @consultation_timings_id
             AND consult_type_id = @consult_type_id
             AND booking_status = 'booking'
             AND is_active = 1";
        }
        #endregion
    }
    //public class UpdateDoctorAvailableTimeReqDTO
    //{
    //    public long? available_id { get; set; }
    //    public int consult_type_id { get; set; }
    //    public long? doctors_id {  get; set; }
    //    public long? clinic_id { get; set; }
    //    public long day_time_id { get; set; }
    //    public int? day_id { get; set; }
    //    public long? consultation_timings_id { get; set; }
    //    public bool is_active { get; set; }
    //    public DateTime? booking_datetime { get; set; }
    //    public string day_type { get; set; }


    //    #region Query

    //    internal static string doctor_available_select()
    //    {
    //        return $@"select available_id from {Tbl.doctor_available}
    //                where doctors_id = @doctors_id AND day_id = @day_id AND consult_type_id = @consult_type_id";
    //    }
    //    internal static string doctor_day_time_update()
    //    {
    //        return $@"UPDATE {Tbl.doctor_day_time}
    //                SET available_id = @available_id, consultation_timings_id = @consultation_timings_id,
    //                clinic_id = @clinic_id, is_active = @is_active
    //                WHERE (day_time_id = @day_time_id)  
    //                OR (available_id = @available_id AND consultation_timings_id = @consultation_timings_id)";
    //    }


    //    internal static string doctor_day_time_insert()
    //    {
    //        return $@"INSERT INTO {Tbl.doctor_day_time}
    //                (available_id, consultation_timings_id,  clinic_id)
    //                VALUES(@available_id, @consultation_timings_id, @clinic_id)";
    //    }

    //    internal static string doctor_available_insert()
    //    {
    //        return $@"INSERT INTO {Tbl.doctor_available}
    //                (doctors_id, day_id, consult_type_id)
    //                VALUES(@doctors_id, @day_id, @consult_type_id)";
    //    }

    //    internal static string doctor_available_update()
    //    {
    //        return $@"UPDATE {Tbl.doctor_available}
    //                SET is_active = 1
    //                WHERE available_id = @available_id";
    //    }

    //    internal static string days_select()
    //    {
    //        return $@"SELECT day_type 
    //                FROM {Tbl.days}
    //                WHERE day_id = @day_id";
    //    }

    //    internal static string consultation_bookings_select()
    //    {
    //        return $@"SELECT consult_type_id
    //                FROM {Tbl.consultation_bookings}
    //                WHERE CAST(booking_datetime AS DATE) = CAST(@booking_datetime AS DATE)
    //                AND consultation_timings_id = @consultation_timings_id
    //                AND consult_type_id = @consult_type_id
    //                AND booking_status = 'booking' 
    //                AND is_active = 1";
    //    }

    //    #endregion

    //}

    public class DoctorLoginReqDTO
    {
        public string phone_no { get; set; }
        public int? otp { get; set; }

        #region Query

        internal static string doctors_select()
        {
            return $@"SELECT doctors_id, gu_id, doctor_name, img_name, date_of_birth, gender, license_number, otp, expiry_datetime, is_available_at_clinic, is_available_on_call
                    FROM {Tbl.doctors}
                    WHERE phone_no = @phone_no
                    AND is_active = 1";
        }

        internal static string doctors_insert()
        {
            return $@"UPDATE {Tbl.doctors}
                    SET otp = @otp,expiry_datetime=DATEADD(MINUTE, 10, GETDATE())
                    WHERE phone_no=@phone_no AND is_active = 1;";
        }

        #endregion
    }
    public class DoctorLoginResDTO
    {
        public long? doctors_id { get; set; }
        public Guid? gu_id { get; set; }
        public string doctor_name { get; set; }
        public string img_name { get; set; }
        public DateTime? date_of_birth { get; set; }
        public char gender { get; set; }
        public string license_number { get; set; }
        public int? otp { get; set; }
        public DateTime? expiry_datetime { get; set; }
        public bool is_available_at_clinic { get; set; }
        public bool is_available_on_call { get; set; }
    }

    public class TapToOnlineOfflineReqDTO
    {
        public long doctors_id { get; set; }
        public bool is_available_on_call { get; set; }
        public string location_latitude { get; set; }
        public string location_longitude { get; set; }

        #region Query


        internal static string doctors_select()
        {
            return $@"SELECT doctors_id 
                    FROM {Tbl.doctors}
                    WHERE doctors_id = @doctors_id AND is_active = 1;";
        }

        internal static string doctors_update()
        {
            return $@"UPDATE {Tbl.doctors}
                    SET location_latitude = @location_latitude, location_longitude= @location_longitude, is_available_on_call = @is_available_on_call
                    WHERE doctors_id = @doctors_id";
        }


        internal static string doctors_available_tranc_insert()
        {
            return $@"INSERT INTO {Tbl.doctors_available_tranc}
                (doctors_id, is_available_on_call, location_latitude, location_longitude)
                VALUES(@doctors_id, @is_available_on_call, @location_latitude, @location_longitude)";
        }

        #endregion
    }

    public class GetUpComingAppointmentListReqDTO
    {
        public long consultation_bookings_id { get; set; }
        public long? doctors_id { get; set; }
        public Guid? gu_id { get; set; }
        public DateTime? booking_datetime { get; set; }
        public string booking_status { get; set; }
        public string payment_status { get; set; }
        public long? patient_id { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public char gender { get; set; }
        public int? consult_type_id { get; set; }
        public string constult_type { get; set; }
        public long consultation_timings_id { get; set; }
        public TimeSpan? consultation_time { get; set; }
        public long? clinic_id { get; set; }
        public string clinic_name { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public string direction_link { get; set; }

        #region Query

        internal static string consultation_bookings_select()
        {
            return $@"SELECT a.consultation_bookings_id, a.gu_id, a.booking_datetime, a.booking_status, a.payment_status, a.doctors_id,
                    b.patient_id, b.patient_name, b.phone_no, b.gender,
                    c.consult_type_id,c.constult_type,
                    d.consultation_timings_id,d.consultation_time,
                    e.clinic_id,e.clinic_name,e.house_no_and_name, e.street_name, e.area_name, e.city, e.direction_link
                    FROM {Tbl.consultation_bookings} AS a
                    LEFT JOIN {Tbl.patients} AS b
                    ON a.patient_id = b.patient_id
                    LEFT JOIN {Tbl.consult_type} AS c
                    ON a.consult_type_id = c.consult_type_id
                    LEFT JOIN {Tbl.consultation_timings} AS d
                    ON a.consultation_timings_id = d.consultation_timings_id
                    LEFT JOIN {Tbl.clinic_master} AS e
                    ON a.clinic_id = e.clinic_id
                    WHERE 
                    doctors_id = @doctors_id and a.is_active = 1
                    AND (@consult_type_id IS NULL OR a.consult_type_id = @consult_type_id)
                    AND (@patient_name IS NULL OR b.patient_name LIKE '%' + @patient_name + '%')
                    AND CAST(a.booking_datetime AS DATE) = CAST(@booking_datetime AS DATE)
                    AND a.booking_status = 'booking'";
        }

        #endregion

    }

    public class GetPastAppointmentListReqDTO
    {
        public long doctors_id { get; set; }
        public int? consult_type_id { get; set; }
        public string patient_name { get; set; }
        public DateTime? from_date { get; set; }
        public DateTime? to_date { get; set; }

        #region Query

        internal static string consultation_bookings_select()
        {
            return $@"SELECT a.consultation_bookings_id, a.gu_id, a.booking_datetime, a.booking_status, a.payment_status, a.doctors_id, a.amount, a.cancelled_by, a.reason,
                    b.patient_id, b.patient_name, b.phone_no, b.gender,
                    c.consult_type_id,c.constult_type,
                    d.consultation_timings_id,d.consultation_time,
                    e.clinic_id,e.clinic_name,e.house_no_and_name, e.street_name, e.area_name, e.city, e.direction_link,
                    f.notes
                    FROM {Tbl.consultation_bookings} AS a
                    LEFT JOIN {Tbl.patients} AS b
                    ON a.patient_id = b.patient_id
                    LEFT JOIN {Tbl.consult_type} AS c
                    ON a.consult_type_id = c.consult_type_id
                    LEFT JOIN {Tbl.consultation_timings} AS d
                    ON a.consultation_timings_id = d.consultation_timings_id
                    LEFT JOIN {Tbl.clinic_master} AS e
                    ON a.clinic_id = e.clinic_id
                    LEFT JOIN {Tbl.consultation_notes} AS f
					ON a.consultation_bookings_id = f.consultation_bookings_id AND f.is_active = 1
                    WHERE 
                    doctors_id = @doctors_id and a.is_active = 1
                    AND (@consult_type_id IS NULL OR a.consult_type_id = @consult_type_id)
                    AND (@patient_name IS NULL OR b.patient_name LIKE '%' + @patient_name + '%')
                    AND a.booking_status <> 'booking'
					AND (@from_date IS NULL OR @to_date IS NULL OR 
					(a.booking_datetime BETWEEN CAST(@from_date AS DATETIME) 
                    AND DATEADD(SECOND, -1, DATEADD(DAY, 1, CAST(@to_date AS DATETIME)))) )";
        }

        #endregion
    }

    public class GetPastAppointmentListResDTO
    {
        public long consultation_bookings_id { get; set; }
        public Guid gu_id { get; set; }
        public DateTime? booking_datetime { get; set; }
        public string booking_status { get; set; }
        public string payment_status { get; set; }
        public double amount { get; set; }
        public string cancelled_by { get; set; }
        public string reason { get; set; }
        public long? doctors_id { get; set; }
        public long? patient_id { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public char gender { get; set; }
        public int? consult_type_id { get; set; }
        public string constult_type { get; set; }
        public long? consultation_timings_id { get; set; }
        public TimeSpan? consultation_time { get; set; }
        public long clinic_id { get; set; }
        public string clinic_name { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public string direction_link { get; set; }
        public string notes { get; set; }
    }

}
