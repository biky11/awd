
ALTER TABLE stud
ALTER COLUMN id INT NOT NULL;

ALTER TABLE stud
ADD CONSTRAINT PK_stud_id PRIMARY KEY (id);

select * from stud;