CREATE TABLE RGON_M (
                        RGON_CD INT PRIMARY KEY,
                        RGON_NM VARCHAR(40),
                        DELETE_FLG CHAR(1),
                        RGON_USE_TYP CHAR(1),
                        DISP_ORDER INT
);

INSERT INTO RGON_M VALUES
                       (1,'北海道','0','1',1),
                       (2,'東北','0','1',2),
                       (3,'関東','0','1',3),
                       (4,'中部','0','1',4),
                       (5,'近畿','0','1',5),
                       (6,'中国','0','1',6),
                       (7,'四国','0','1',7),
                       (8,'九州','0','1',8),
                       (9,'海外','0','1',9);