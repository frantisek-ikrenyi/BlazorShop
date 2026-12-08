-- Oracle seed data: submit this complete BEGIN/END block as one EF Core command.
-- No SQL*Plus slash separator and no COMMIT: the caller controls the transaction.
-- Empty strings replaced with a single space to avoid Oracle empty-string NULLs.
BEGIN
INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (1, 1, 0, 'DE', 49, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (2, 1, 0, 'AT', 43, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (3, 1, 0, 'BE', 32, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (4, 2, 0, 'CA', 1, 0, 1, 0, 1, 'LNL NL', 0);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (5, 3, 0, 'C', 86, 0, 0, 0, 1, 'NNNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (6, 1, 0, 'ES', 34, 0, 0, 1, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (7, 1, 0, 'FI', 358, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (8, 1, 0, 'FR', 33, 1, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (9, 1, 0, 'GR', 30, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (10, 1, 0, 'IT', 39, 0, 1, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (11, 3, 0, 'JP', 81, 0, 1, 0, 1, 'NNN-NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (12, 1, 0, 'LU', 352, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (13, 1, 0, 'NL', 31, 0, 0, 0, 1, 'NNNN LL', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (14, 1, 0, 'PL', 48, 0, 0, 0, 1, 'NN-NN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (15, 1, 0, 'PT', 351, 0, 0, 0, 1, 'NNNN-NN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (16, 1, 0, 'CZ', 420, 0, 0, 0, 1, 'NNN N', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (17, 7, 0, 'GB', 44, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (18, 1, 0, 'SE', 46, 0, 0, 0, 1, 'NNN N', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (19, 7, 0, 'CH', 41, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (20, 1, 0, 'DK', 45, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (21, 2, 0, 'US', 1, 1, 1, 0, 1, 'NNNN', 0);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (22, 3, 0, 'HK', 852, 0, 0, 0, 0, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (23, 7, 0, 'NO', 47, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (24, 5, 0, 'AU', 61, 0, 1, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (25, 3, 0, 'SG', 65, 0, 0, 0, 1, 'NNNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (26, 1, 0, 'IE', 353, 0, 0, 0, 0, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (27, 5, 0, 'NZ', 64, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (28, 3, 0, 'KR', 82, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (29, 3, 0, 'IL', 972, 0, 0, 0, 1, 'NNNNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (30, 4, 0, 'ZA', 27, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (31, 4, 0, 'NG', 234, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (32, 4, 0, 'CI', 225, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (33, 4, 0, 'TG', 228, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (34, 6, 0, 'BO', 591, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (35, 4, 0, 'MU', 230, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (36, 1, 0, 'RO', 40, 0, 0, 0, 1, 'NNNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (37, 1, 0, 'SK', 421, 1, 0, 0, 1, 'NNN N', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (38, 4, 0, 'DZ', 213, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (39, 2, 0, 'AS', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (40, 7, 0, 'AD', 376, 0, 0, 0, 1, 'CNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (41, 4, 0, 'AO', 244, 0, 0, 0, 0, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (42, 8, 0, 'AI', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (43, 2, 0, 'AG', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (44, 6, 0, 'AR', 54, 0, 1, 0, 1, 'LNNNNLLL', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (45, 3, 0, 'AM', 374, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (46, 8, 0, 'AW', 297, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (47, 3, 0, 'AZ', 994, 0, 0, 0, 1, 'CNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (48, 2, 0, 'BS', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (49, 3, 0, 'BH', 973, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (50, 3, 0, 'BD', 880, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (51, 2, 0, 'BB', 0, 0, 0, 0, 1, 'CNNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (52, 7, 0, 'BY', 0, 0, 0, 0, 1, 'NNNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (53, 8, 0, 'BZ', 501, 0, 0, 0, 0, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (54, 4, 0, 'BJ', 229, 0, 0, 0, 0, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (55, 2, 0, 'BM', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (56, 3, 0, 'BT', 975, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (57, 4, 0, 'BW', 267, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (58, 6, 0, 'BR', 55, 0, 0, 0, 1, 'NNNNN-NN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (59, 3, 0, 'B', 673, 0, 0, 0, 1, 'LLNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (60, 4, 0, 'BF', 226, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (61, 3, 0, 'MM', 95, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (62, 4, 0, 'BI', 257, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (63, 3, 0, 'KH', 855, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (64, 4, 0, 'CM', 237, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (65, 4, 0, 'CV', 238, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (66, 4, 0, 'CF', 236, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (67, 4, 0, 'TD', 235, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (68, 6, 0, 'CL', 56, 0, 0, 0, 1, 'NNN-NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (69, 6, 0, 'CO', 57, 0, 0, 0, 1, 'NNNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (70, 4, 0, 'KM', 269, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (71, 4, 0, 'CD', 243, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (72, 4, 0, 'CG', 242, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (73, 8, 0, 'CR', 506, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (74, 1, 0, 'HR', 385, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (75, 8, 0, 'CU', 53, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (76, 1, 0, 'CY', 357, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (77, 4, 0, 'DJ', 253, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (78, 8, 0, 'DM', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (79, 8, 0, 'DO', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (80, 3, 0, 'TL', 670, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (81, 6, 0, 'EC', 593, 0, 0, 0, 1, 'CNNNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (82, 4, 0, 'EG', 20, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (83, 8, 0, 'SV', 503, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (84, 4, 0, 'GQ', 240, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (85, 4, 0, 'ER', 291, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (86, 1, 0, 'EE', 372, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (87, 4, 0, 'ET', 251, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (88, 8, 0, 'FK', 0, 0, 0, 0, 1, 'LLLL NLL', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (89, 7, 0, 'FO', 298, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (90, 5, 0, 'FJ', 679, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (91, 4, 0, 'GA', 241, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (92, 4, 0, 'GM', 220, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (93, 3, 0, 'GE', 995, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (94, 4, 0, 'GH', 233, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (95, 8, 0, 'GD', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (96, 7, 0, 'GL', 299, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (97, 7, 0, 'GI', 350, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (98, 8, 0, 'GP', 590, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (99, 5, 0, 'GU', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (100, 8, 0, 'GT', 502, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (101, 7, 0, 'GG', 0, 0, 0, 0, 1, 'LLN NLL', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (102, 4, 0, 'G', 224, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (103, 4, 0, 'GW', 245, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (104, 6, 0, 'GY', 592, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (105, 8, 0, 'HT', 509, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (106, 7, 0, 'VA', 379, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (107, 8, 0, 'H', 504, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (108, 7, 0, 'IS', 354, 0, 0, 0, 1, 'NN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (109, 3, 0, 'I', 91, 0, 1, 0, 1, 'NNN NN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (110, 3, 0, 'ID', 62, 0, 1, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (111, 3, 0, 'IR', 98, 0, 0, 0, 1, 'NNNNN-NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (112, 3, 0, 'IQ', 964, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (113, 7, 0, 'IM', 0, 0, 0, 0, 1, 'CN NLL', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (114, 8, 0, 'JM', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (115, 7, 0, 'JE', 0, 0, 0, 0, 1, 'CN NLL', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (116, 3, 0, 'JO', 962, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (117, 3, 0, 'KZ', 7, 0, 0, 0, 1, 'NNNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (118, 4, 0, 'KE', 254, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (119, 5, 0, 'KI', 686, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (120, 3, 0, 'KP', 850, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (121, 3, 0, 'KW', 965, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (122, 3, 0, 'KG', 996, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (123, 3, 0, 'LA', 856, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (124, 1, 0, 'LV', 371, 0, 0, 0, 1, 'C-NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (125, 3, 0, 'LB', 961, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (126, 4, 0, 'LS', 266, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (127, 4, 0, 'LR', 231, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (128, 4, 0, 'LY', 218, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (129, 7, 0, 'LI', 423, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (130, 1, 0, 'LT', 370, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (131, 3, 0, 'MO', 853, 0, 0, 0, 0, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (132, 7, 0, 'MK', 389, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (133, 4, 0, 'MG', 261, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (134, 4, 0, 'MW', 265, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (135, 3, 0, 'MY', 60, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (136, 3, 0, 'MV', 960, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (137, 4, 0, 'ML', 223, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (138, 1, 0, 'MT', 356, 0, 0, 0, 1, 'LLL NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (139, 5, 0, 'MH', 692, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (140, 8, 0, 'MQ', 596, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (141, 4, 0, 'MR', 222, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (142, 1, 0, 'HU', 36, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (143, 4, 0, 'YT', 262, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (144, 2, 0, 'MX', 52, 0, 1, 1, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (145, 5, 0, 'FM', 691, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (146, 7, 0, 'MD', 373, 0, 0, 0, 1, 'C-NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (147, 7, 0, 'MC', 377, 0, 0, 0, 1, '980N', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (148, 3, 0, 'M', 976, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (149, 7, 0, 'ME', 382, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (150, 8, 0, 'MS', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (151, 4, 0, 'MA', 212, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (152, 4, 0, 'MZ', 258, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (153, 4, 0, 'NA', 264, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (154, 5, 0, 'NR', 674, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (155, 3, 0, 'NP', 977, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (156, 5, 0, 'NC', 687, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (157, 8, 0, 'NI', 505, 0, 0, 0, 1, 'NNNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (158, 4, 0, 'NE', 227, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (159, 5, 0, 'NU', 683, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (160, 5, 0, 'NF', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (161, 5, 0, 'MP', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (162, 3, 0, 'OM', 968, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (163, 3, 0, 'PK', 92, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (164, 5, 0, 'PW', 680, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (165, 3, 0, 'PS', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (166, 8, 0, 'PA', 507, 0, 0, 0, 1, 'NNNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (167, 5, 0, 'PG', 675, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (168, 6, 0, 'PY', 595, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (169, 6, 0, 'PE', 51, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (170, 3, 0, 'PH', 63, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (171, 5, 0, 'P', 0, 0, 0, 0, 1, 'LLLL NLL', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (172, 8, 0, 'PR', 0, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (173, 3, 0, 'QA', 974, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (174, 4, 0, 'RE', 262, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (175, 7, 0, 'RU', 7, 0, 0, 0, 1, 'NNNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (176, 4, 0, 'RW', 250, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (177, 8, 0, 'BL', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (178, 8, 0, 'K', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (179, 8, 0, 'LC', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (180, 8, 0, 'MF', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (181, 8, 0, 'PM', 508, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (182, 8, 0, 'VC', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (183, 5, 0, 'WS', 685, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (184, 7, 0, 'SM', 378, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (185, 4, 0, 'ST', 239, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (186, 3, 0, 'SA', 966, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (187, 4, 0, 'S', 221, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (188, 7, 0, 'RS', 381, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (189, 4, 0, 'SC', 248, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (190, 4, 0, 'SL', 232, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (191, 1, 0, 'SI', 386, 0, 0, 0, 1, 'C-NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (192, 5, 0, 'SB', 677, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (193, 4, 0, 'SO', 252, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (194, 8, 0, 'GS', 0, 0, 0, 0, 1, 'LLLL NLL', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (195, 3, 0, 'LK', 94, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (196, 4, 0, 'SD', 249, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (197, 8, 0, 'SR', 597, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (198, 7, 0, 'SJ', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (199, 4, 0, 'SZ', 268, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (200, 3, 0, 'SY', 963, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (201, 3, 0, 'TW', 886, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (202, 3, 0, 'TJ', 992, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (203, 4, 0, 'TZ', 255, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (204, 3, 0, 'TH', 66, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (205, 5, 0, 'TK', 690, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (206, 5, 0, 'TO', 676, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (207, 6, 0, 'TT', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (208, 4, 0, 'T', 216, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (209, 7, 0, 'TR', 90, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (210, 3, 0, 'TM', 993, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (211, 8, 0, 'TC', 0, 0, 0, 0, 1, 'LLLL NLL', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (212, 5, 0, 'TV', 688, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (213, 4, 0, 'UG', 256, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (214, 7, 0, 'UA', 380, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (215, 3, 0, 'AE', 971, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (216, 6, 0, 'UY', 598, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (217, 3, 0, 'UZ', 998, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (218, 5, 0, 'VU', 678, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (219, 6, 0, 'VE', 58, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (220, 3, 0, 'V', 84, 0, 0, 0, 1, 'NNNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (221, 2, 0, 'VG', 0, 0, 0, 0, 1, 'CNNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (222, 2, 0, 'VI', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (223, 5, 0, 'WF', 681, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (224, 4, 0, 'EH', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (225, 3, 0, 'YE', 967, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (226, 4, 0, 'ZM', 260, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (227, 4, 0, 'ZW', 263, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (228, 7, 0, 'AL', 355, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (229, 3, 0, 'AF', 93, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (230, 5, 0, 'AQ', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (231, 7, 0, 'BA', 387, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (232, 5, 0, 'IO', 0, 0, 0, 0, 1, 'LLLL NLL', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (233, 1, 0, 'BG', 359, 0, 0, 0, 1, 'NNN', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (234, 8, 0, 'KY', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (235, 3, 0, 'CX', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (236, 3, 0, 'CC', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (237, 5, 0, 'CK', 682, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (238, 6, 0, 'GF', 594, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (239, 5, 0, 'PF', 689, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (240, 5, 0, 'TF', 0, 0, 0, 0, 1, ' ', 1);

INSERT INTO "ESHOP"."eshop_country" ("id_country", "id_zone", "id_currency", "iso_code", "call_prefix", "active", "contains_states", "need_identification_number", "need_zip_code", "zip_code_format", "display_tax_label") VALUES (241, 7, 0, 'AX', 0, 0, 0, 0, 1, 'NNNN', 1);

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (1, 1, 'Germany');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (2, 1, 'Austria');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (3, 1, 'Belgium');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (4, 1, 'Canada');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (5, 1, 'China');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (6, 1, 'Spai');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (7, 1, 'Finland');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (8, 1, 'France');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (9, 1, 'Greece');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (10, 1, 'Italy');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (11, 1, 'Japa');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (12, 1, 'Luxembourg');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (13, 1, 'Netherlands');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (14, 1, 'Poland');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (15, 1, 'Portugal');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (16, 1, 'Czechia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (17, 1, 'United Kingdom');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (18, 1, 'Swede');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (19, 1, 'Switzerland');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (20, 1, 'Denmark');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (21, 1, 'United States');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (22, 1, 'Hong Kong SAR China');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (23, 1, 'Norway');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (24, 1, 'Australia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (25, 1, 'Singapore');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (26, 1, 'Ireland');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (27, 1, 'New Zealand');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (28, 1, 'South Korea');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (29, 1, 'Israel');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (30, 1, 'South Africa');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (31, 1, 'Nigeria');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (32, 1, 'Côte d’Ivoire');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (33, 1, 'To');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (34, 1, 'Bolivia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (35, 1, 'Mauritius');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (36, 1, 'Romania');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (37, 1, 'Slovakia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (38, 1, 'Algeria');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (39, 1, 'American Samoa');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (40, 1, 'Andorra');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (41, 1, 'Anla');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (42, 1, 'Anguilla');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (43, 1, 'Antigua & Barbuda');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (44, 1, 'Argentina');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (45, 1, 'Armenia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (46, 1, 'Aruba');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (47, 1, 'Azerbaija');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (48, 1, 'Bahamas');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (49, 1, 'Bahrai');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (50, 1, 'Bangladesh');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (51, 1, 'Barbados');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (52, 1, 'Belarus');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (53, 1, 'Belize');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (54, 1, 'Beni');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (55, 1, 'Bermuda');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (56, 1, 'Bhuta');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (57, 1, 'Botswana');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (58, 1, 'Brazil');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (59, 1, 'Brunei');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (60, 1, 'Burkina Faso');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (61, 1, 'Myanmar (Burma);');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (62, 1, 'Burundi');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (63, 1, 'Cambodia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (64, 1, 'Cameroo');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (65, 1, 'Cape Verde');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (66, 1, 'Central African Republic');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (67, 1, 'Chad');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (68, 1, 'Chile');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (69, 1, 'Colombia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (70, 1, 'Comoros');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (71, 1, 'Con - Kinshasa');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (72, 1, 'Con - Brazzaville');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (73, 1, 'Costa Rica');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (74, 1, 'Croatia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (75, 1, 'Cuba');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (76, 1, 'Cyprus');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (77, 1, 'Djibouti');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (78, 1, 'Dominica');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (79, 1, 'Dominican Republic');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (80, 1, 'Timor-Leste');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (81, 1, 'Ecuador');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (82, 1, 'Egypt');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (83, 1, 'El Salvador');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (84, 1, 'Equatorial Guinea');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (85, 1, 'Eritrea');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (86, 1, 'Estonia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (87, 1, 'Ethiopia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (88, 1, 'Falkland Islands');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (89, 1, 'Faroe Islands');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (90, 1, 'Fiji');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (91, 1, 'Gabo');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (92, 1, 'Gambia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (93, 1, 'Georgia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (94, 1, 'Ghana');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (95, 1, 'Grenada');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (96, 1, 'Greenland');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (97, 1, 'Gibraltar');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (98, 1, 'Guadeloupe');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (99, 1, 'Guam');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (100, 1, 'Guatemala');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (101, 1, 'Guernsey');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (102, 1, 'Guinea');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (103, 1, 'Guinea-Bissau');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (104, 1, 'Guyana');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (105, 1, 'Haiti');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (106, 1, 'Vatican City');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (107, 1, 'Honduras');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (108, 1, 'Iceland');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (109, 1, 'India');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (110, 1, 'Indonesia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (111, 1, 'Ira');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (112, 1, 'Iraq');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (113, 1, 'Isle of Ma');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (114, 1, 'Jamaica');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (115, 1, 'Jersey');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (116, 1, 'Jorda');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (117, 1, 'Kazakhsta');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (118, 1, 'Kenya');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (119, 1, 'Kiribati');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (120, 1, 'North Korea');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (121, 1, 'Kuwait');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (122, 1, 'Kyrgyzsta');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (123, 1, 'Laos');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (124, 1, 'Latvia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (125, 1, 'Lebano');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (126, 1, 'Lesotho');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (127, 1, 'Liberia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (128, 1, 'Libya');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (129, 1, 'Liechtenstei');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (130, 1, 'Lithuania');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (131, 1, 'Macao SAR China');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (132, 1, 'North Macedonia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (133, 1, 'Madagascar');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (134, 1, 'Malawi');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (135, 1, 'Malaysia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (136, 1, 'Maldives');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (137, 1, 'Mali');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (138, 1, 'Malta');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (139, 1, 'Marshall Islands');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (140, 1, 'Martinique');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (141, 1, 'Mauritania');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (142, 1, 'Hungary');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (143, 1, 'Mayotte');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (144, 1, 'Mexico');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (145, 1, 'Micronesia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (146, 1, 'Moldova');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (147, 1, 'Monaco');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (148, 1, 'Monlia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (149, 1, 'Montenegro');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (150, 1, 'Montserrat');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (151, 1, 'Morocco');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (152, 1, 'Mozambique');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (153, 1, 'Namibia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (154, 1, 'Nauru');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (155, 1, 'Nepal');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (156, 1, 'New Caledonia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (157, 1, 'Nicaragua');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (158, 1, 'Niger');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (159, 1, 'Niue');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (160, 1, 'Norfolk Island');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (161, 1, 'Northern Mariana Islands');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (162, 1, 'Oma');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (163, 1, 'Pakista');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (164, 1, 'Palau');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (165, 1, 'Palestinian Territories');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (166, 1, 'Panama');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (167, 1, 'Papua New Guinea');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (168, 1, 'Paraguay');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (169, 1, 'Peru');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (170, 1, 'Philippines');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (171, 1, 'Pitcairn Islands');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (172, 1, 'Puerto Rico');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (173, 1, 'Qatar');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (174, 1, 'Réunio');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (175, 1, 'Russia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (176, 1, 'Rwanda');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (177, 1, 'St. Barthélemy');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (178, 1, 'St. Kitts & Nevis');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (179, 1, 'St. Lucia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (180, 1, 'St. Marti');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (181, 1, 'St. Pierre & Miquelo');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (182, 1, 'St. Vincent & Grenadines');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (183, 1, 'Samoa');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (184, 1, 'San Marino');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (185, 1, 'São Tomé & Príncipe');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (186, 1, 'Saudi Arabia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (187, 1, 'Senegal');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (188, 1, 'Serbia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (189, 1, 'Seychelles');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (190, 1, 'Sierra Leone');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (191, 1, 'Slovenia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (192, 1, 'Solomon Islands');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (193, 1, 'Somalia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (194, 1, 'South Georgia & South Sandwich Islands');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (195, 1, 'Sri Lanka');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (196, 1, 'Suda');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (197, 1, 'Suriname');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (198, 1, 'Svalbard & Jan Maye');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (199, 1, 'Eswatini');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (200, 1, 'Syria');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (201, 1, 'Taiwa');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (202, 1, 'Tajikista');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (203, 1, 'Tanzania');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (204, 1, 'Thailand');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (205, 1, 'Tokelau');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (206, 1, 'Tonga');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (207, 1, 'Trinidad & Toba');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (208, 1, 'Tunisia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (209, 1, 'Türkiye');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (210, 1, 'Turkmenista');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (211, 1, 'Turks & Caicos Islands');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (212, 1, 'Tuvalu');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (213, 1, 'Uganda');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (214, 1, 'Ukraine');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (215, 1, 'United Arab Emirates');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (216, 1, 'Uruguay');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (217, 1, 'Uzbekista');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (218, 1, 'Vanuatu');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (219, 1, 'Venezuela');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (220, 1, 'Vietnam');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (221, 1, 'British Virgin Islands');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (222, 1, 'U.S. Virgin Islands');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (223, 1, 'Wallis & Futuna');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (224, 1, 'Western Sahara');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (225, 1, 'Yeme');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (226, 1, 'Zambia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (227, 1, 'Zimbabwe');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (228, 1, 'Albania');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (229, 1, 'Afghanista');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (230, 1, 'Antarctica');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (231, 1, 'Bosnia & Herzevina');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (232, 1, 'British Indian Ocean Territory');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (233, 1, 'Bulgaria');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (234, 1, 'Cayman Islands');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (235, 1, 'Christmas Island');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (236, 1, 'Cocos (Keeling); Islands');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (237, 1, 'Cook Islands');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (238, 1, 'French Guiana');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (239, 1, 'French Polynesia');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (240, 1, 'French Southern Territories');

INSERT INTO "ESHOP"."eshop_country_lang" ("id_country", "id_lang", "name") VALUES (241, 1, 'Åland Islands');



INSERT INTO "ESHOP"."eshop_currency" ("id_currency", "name", "iso_code", "numeric_iso_code", "precision", "conversion_rate", "deleted", "active", "unofficial", "modified") VALUES  (1, 'Pound Sterling', 'GBP', '826', 2, 1.00, 0, 1, 0, 0);

INSERT INTO "ESHOP"."eshop_currency_lang" ("id_currency", "id_lang", "name", "symbol", "pattern") VALUES (1, 1, 'Pound Sterling', '£', ' ');

INSERT INTO "ESHOP"."eshop_currency_shop" ("id_currency", "id_shop", "conversion_rate") VALUES (1, 1, 1.00);


INSERT INTO "ESHOP"."eshop_gender" ("id_gender", "type") VALUES (1, 0);

INSERT INTO "ESHOP"."eshop_gender" ("id_gender", "type") VALUES (2, 1);


INSERT INTO "ESHOP"."eshop_gender_lang" ("id_gender", "id_lang", "name") VALUES (1, 1, 'Mr.');

INSERT INTO "ESHOP"."eshop_gender_lang" ("id_gender", "id_lang", "name") VALUES (2, 1, 'Mrs.');

INSERT INTO "ESHOP"."eshop_lang" ("id_lang", "name", "active", "iso_code", "language_code", "locale", "date_format_lite", "date_format_full", "is_rtl") VALUES (1, 'English', 1, 'E', 'E', 'E', 'm/D/y', 'm/d/Y H:i:s', 0);

INSERT INTO "ESHOP"."eshop_lang" ("id_lang", "name", "active", "iso_code", "language_code", "locale", "date_format_lite", "date_format_full", "is_rtl") VALUES (2, 'Slovenčina', 1, 'SK', 'SK', 'SK', 'd.m.Y', 'd.m.Y H:i:s', 0);

INSERT INTO "ESHOP"."eshop_lang" ("id_lang", "name", "active", "iso_code", "language_code", "locale", "date_format_lite", "date_format_full", "is_rtl") VALUES (3, 'Deutsch', 1, 'DE', 'DE', 'DE', 'd.m.Y', 'd.m.Y H:i:s', 0);

INSERT INTO "ESHOP"."eshop_lang" ("id_lang", "name", "active", "iso_code", "language_code", "locale", "date_format_lite", "date_format_full", "is_rtl") VALUES (4, 'Čeština', 1, 'CS', 'CS', 'CS', 'd.m.Y', 'd.m.Y H:i:s', 0);

INSERT INTO "ESHOP"."eshop_shop" ("id_shop", "id_shop_group", "name", "color", "id_category", "theme_name", "active", "deleted") VALUES (1, 1, 'BioHealingLight', ' ', 1, 'classic', 1, 0);
INSERT INTO "ESHOP"."eshop_shop_group" ("id_shop_group", "name", "color", "share_customer", "share_order", "share_stock", "active", "deleted") VALUES (1, 'Default', ' ', 0, 0, 0, 1, 0);


INSERT INTO "ESHOP"."eshop_tax" ("id_tax", "rate", "active", "deleted") VALUES (1, 20.00, 1, 0);

INSERT INTO "ESHOP"."eshop_tax" ("id_tax", "rate", "active", "deleted") VALUES (2, 5.00, 1, 0);

INSERT INTO "ESHOP"."eshop_tax" ("id_tax", "rate", "active", "deleted") VALUES (3, 0.00, 1, 0);

INSERT INTO "ESHOP"."eshop_tax_lang" ("id_tax", "id_lang", "name") VALUES (1, 1, 'VAT UK 20');

INSERT INTO "ESHOP"."eshop_tax_lang" ("id_tax", "id_lang", "name") VALUES (2, 1, 'VAT UK Reduced');

INSERT INTO "ESHOP"."eshop_tax_lang" ("id_tax", "id_lang", "name") VALUES (3, 1, 'VAT UK Zero');

INSERT INTO "ESHOP"."eshop_tax_rule" ("id_tax_rule", "id_tax_rules_group", "id_country", "id_state", "zipcode_from", "zipcode_to", "id_tax", "behavior", "description") VALUES (2, 1, 17, 0, '0', '0', 1, 0, ' ');

INSERT INTO "ESHOP"."eshop_tax_rule" ("id_tax_rule", "id_tax_rules_group", "id_country", "id_state", "zipcode_from", "zipcode_to", "id_tax", "behavior", "description") VALUES (3, 2, 17, 0, '0', '0', 2, 0, ' ');

INSERT INTO "ESHOP"."eshop_tax_rule" ("id_tax_rule", "id_tax_rules_group", "id_country", "id_state", "zipcode_from", "zipcode_to", "id_tax", "behavior", "description") VALUES (4, 3, 17, 0, '0', '0', 3, 0, ' ');

INSERT INTO "ESHOP"."eshop_tax_rules_group" ("id_tax_rules_group", "name", "active", "deleted", "date_add", "date_upd") VALUES (1, 'UK Standard Rate (20%);', 1, 0, TIMESTAMP '2025-10-17 00:00:00.0000000', TIMESTAMP '2025-10-17 00:00:00.0000000');

INSERT INTO "ESHOP"."eshop_tax_rules_group" ("id_tax_rules_group", "name", "active", "deleted", "date_add", "date_upd") VALUES (2, 'UK Reduced Tate (5%);', 1, 0, TIMESTAMP '2025-10-17 00:00:00.0000000', TIMESTAMP '2025-10-17 00:00:00.0000000');

INSERT INTO "ESHOP"."eshop_tax_rules_group" ("id_tax_rules_group", "name", "active", "deleted", "date_add", "date_upd") VALUES (3, 'UK Zero Rate (0%);', 1, 0, TIMESTAMP '2025-10-17 00:00:00.0000000', TIMESTAMP '2025-10-17 00:00:00.0000000');


INSERT INTO "ESHOP"."eshop_tax_rules_group_shop" ("id_tax_rules_group", "id_shop") VALUES (1, 1);

INSERT INTO "ESHOP"."eshop_tax_rules_group_shop" ("id_tax_rules_group", "id_shop") VALUES (2, 1);

INSERT INTO "ESHOP"."eshop_tax_rules_group_shop" ("id_tax_rules_group", "id_shop") VALUES (3, 1);

INSERT INTO "ESHOP"."eshop_manufacturer" ("id_manufacturer" ,"name", "active", "date_add", "date_upd") VALUES (1, 'default', 1, TIMESTAMP '2025-10-17 00:00:00.0000000', TIMESTAMP '2025-10-17 00:00:00.0000000');
END;
