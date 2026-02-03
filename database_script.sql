--
-- PostgreSQL database dump
--

\restrict cFPhgiS8AZRLUYGyoegUQ1NVBgxzLROn8WJe1PuIiAcYeSmzBjTD6cvK224c7O7

-- Dumped from database version 14.19
-- Dumped by pg_dump version 18.0

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Name: public; Type: SCHEMA; Schema: -; Owner: postgres
--

-- *not* creating schema, since initdb creates it


ALTER SCHEMA public OWNER TO postgres;

--
-- Name: arac_kiraya_verildi(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.arac_kiraya_verildi() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    UPDATE arac
    SET durum = 'Kirada'
    WHERE arac_id = NEW.arac_id;

    INSERT INTO logkayit(islem)
    VALUES ('Araç kiralandı: ' || NEW.arac_id);

    RETURN NEW;
END;
$$;


ALTER FUNCTION public.arac_kiraya_verildi() OWNER TO postgres;

--
-- Name: arac_satildi(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.arac_satildi() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    UPDATE arac
    SET durum = 'Satıldı'
    WHERE arac_id = NEW.arac_id;

    INSERT INTO logkayit(islem)
    VALUES ('Araç satıldı: ' || NEW.arac_id);
  
    RETURN NEW;
END;
$$;


ALTER FUNCTION public.arac_satildi() OWNER TO postgres;

--
-- Name: f_aylik_satis_geliri(integer, integer); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.f_aylik_satis_geliri(p_ay integer, p_yil integer) RETURNS numeric
    LANGUAGE plpgsql
    AS $$
DECLARE
    toplam NUMERIC;
BEGIN
    SELECT COALESCE(SUM(fiyat), 0) INTO toplam
    FROM satis
    WHERE EXTRACT(MONTH FROM satis_tarihi) = p_ay
      AND EXTRACT(YEAR FROM satis_tarihi) = p_yil;

    RETURN toplam;
END;
$$;


ALTER FUNCTION public.f_aylik_satis_geliri(p_ay integer, p_yil integer) OWNER TO postgres;

--
-- Name: f_bakim_maliyeti(integer); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.f_bakim_maliyeti(p_arac_id integer) RETURNS numeric
    LANGUAGE plpgsql
    AS $$
DECLARE
    toplam NUMERIC;
BEGIN
    SELECT COALESCE(SUM(maliyet), 0)
    INTO toplam
    FROM bakim
    WHERE arac_id = p_arac_id;

    RETURN toplam;
END;
$$;


ALTER FUNCTION public.f_bakim_maliyeti(p_arac_id integer) OWNER TO postgres;

--
-- Name: f_kira_ucreti_hesapla(integer, integer); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.f_kira_ucreti_hesapla(p_arac_id integer, p_gun integer) RETURNS numeric
    LANGUAGE plpgsql
    AS $$
DECLARE
    fiyat NUMERIC;
BEGIN
    SELECT temel_fiyat INTO fiyat
    FROM arac
    WHERE arac_id = p_arac_id;

    RETURN fiyat * p_gun;
END;
$$;


ALTER FUNCTION public.f_kira_ucreti_hesapla(p_arac_id integer, p_gun integer) OWNER TO postgres;

--
-- Name: f_musait_araclar(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.f_musait_araclar() RETURNS TABLE(arac_id integer, marka character varying, model character varying, yil integer, kilometre integer, temel_fiyat numeric, tur character varying)
    LANGUAGE plpgsql
    AS $$
BEGIN
    RETURN QUERY
    SELECT 
        a.arac_id,
        a.marka,
        a.model,
        a.yil,
        a.kilometre,
        a.temel_fiyat,
        a.tur
    FROM arac a
    WHERE a.durum = 'Müsait';
END;
$$;


ALTER FUNCTION public.f_musait_araclar() OWNER TO postgres;

--
-- Name: kiralama_bitti(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.kiralama_bitti() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    IF NEW.bitis_tarihi < CURRENT_DATE THEN
        UPDATE arac
        SET durum = 'Müsait'
        WHERE arac_id = NEW.arac_id;

        INSERT INTO logkayit(islem)
        VALUES ('Kiralama süresi bitti: ' || NEW.arac_id);
    END IF;

    RETURN NEW;
END;
$$;


ALTER FUNCTION public.kiralama_bitti() OWNER TO postgres;

--
-- Name: log_yeni_arac(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.log_yeni_arac() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    INSERT INTO logkayit(islem)
    VALUES ('Yeni araç eklendi: ' || NEW.marka || ' ' || NEW.model);
    RETURN NEW;
END;
$$;


ALTER FUNCTION public.log_yeni_arac() OWNER TO postgres;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: araba; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.araba (
    arac_id integer NOT NULL,
    kasa_tipi character varying(30)
);


ALTER TABLE public.araba OWNER TO postgres;

--
-- Name: arac; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.arac (
    arac_id integer NOT NULL,
    marka character varying(40) NOT NULL,
    model character varying(40) NOT NULL,
    yil integer,
    kilometre integer,
    kiralama_fiyat numeric(10,2) NOT NULL,
    durum character varying(15) DEFAULT 'Müsait'::character varying,
    tur character varying(15) NOT NULL,
    satis_fiyat numeric(10,2),
    CONSTRAINT arac_yil_check CHECK ((yil >= 1900))
);


ALTER TABLE public.arac OWNER TO postgres;

--
-- Name: arac_arac_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.arac_arac_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.arac_arac_id_seq OWNER TO postgres;

--
-- Name: arac_arac_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.arac_arac_id_seq OWNED BY public.arac.arac_id;


--
-- Name: aracfoto; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.aracfoto (
    foto_id integer NOT NULL,
    arac_id integer
);


ALTER TABLE public.aracfoto OWNER TO postgres;

--
-- Name: aracfoto_foto_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.aracfoto_foto_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.aracfoto_foto_id_seq OWNER TO postgres;

--
-- Name: aracfoto_foto_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.aracfoto_foto_id_seq OWNED BY public.aracfoto.foto_id;


--
-- Name: bakim; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.bakim (
    bakim_id integer NOT NULL,
    arac_id integer,
    aciklama character varying(200),
    bakim_tarihi date
);


ALTER TABLE public.bakim OWNER TO postgres;

--
-- Name: bakim_bakim_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.bakim_bakim_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.bakim_bakim_id_seq OWNER TO postgres;

--
-- Name: bakim_bakim_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.bakim_bakim_id_seq OWNED BY public.bakim.bakim_id;


--
-- Name: calisan; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.calisan (
    calisan_id integer NOT NULL,
    sube_id integer,
    ad character varying(60) NOT NULL,
    gorev character varying(40),
    maas numeric(10,2),
    telefon character varying(20)
);


ALTER TABLE public.calisan OWNER TO postgres;

--
-- Name: calisan_calisan_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.calisan_calisan_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.calisan_calisan_id_seq OWNER TO postgres;

--
-- Name: calisan_calisan_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.calisan_calisan_id_seq OWNED BY public.calisan.calisan_id;


--
-- Name: kamyonet; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.kamyonet (
    arac_id integer NOT NULL,
    dingil_sayisi integer
);


ALTER TABLE public.kamyonet OWNER TO postgres;

--
-- Name: kiralama; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.kiralama (
    kiralama_id integer NOT NULL,
    arac_id integer,
    musteri_id integer,
    calisan_id integer,
    baslangic_tarihi date NOT NULL,
    bitis_tarihi date NOT NULL,
    toplam_ucret numeric(10,2),
    durum character varying(20) DEFAULT 'Aktif'::character varying,
    teslim_durum character varying(20) DEFAULT 'Teslim Edilmedi'::character varying
);


ALTER TABLE public.kiralama OWNER TO postgres;

--
-- Name: kiralama_kiralama_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.kiralama_kiralama_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.kiralama_kiralama_id_seq OWNER TO postgres;

--
-- Name: kiralama_kiralama_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.kiralama_kiralama_id_seq OWNED BY public.kiralama.kiralama_id;


--
-- Name: kiralamaodeme; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.kiralamaodeme (
    odeme_id integer NOT NULL,
    kiralama_id integer,
    miktar numeric(10,2),
    odeme_tarihi date,
    yontem character varying(20)
);


ALTER TABLE public.kiralamaodeme OWNER TO postgres;

--
-- Name: kiralamaodeme_odeme_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.kiralamaodeme_odeme_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.kiralamaodeme_odeme_id_seq OWNER TO postgres;

--
-- Name: kiralamaodeme_odeme_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.kiralamaodeme_odeme_id_seq OWNED BY public.kiralamaodeme.odeme_id;


--
-- Name: logkayit; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.logkayit (
    log_id integer NOT NULL,
    islem character varying(200),
    tarih timestamp without time zone DEFAULT now(),
    aciklama text
);


ALTER TABLE public.logkayit OWNER TO postgres;

--
-- Name: logkayit_log_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.logkayit_log_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.logkayit_log_id_seq OWNER TO postgres;

--
-- Name: logkayit_log_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.logkayit_log_id_seq OWNED BY public.logkayit.log_id;


--
-- Name: motosiklet; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.motosiklet (
    arac_id integer NOT NULL,
    motor_hacmi integer
);


ALTER TABLE public.motosiklet OWNER TO postgres;

--
-- Name: musteri; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.musteri (
    musteri_id integer NOT NULL,
    ad character varying(60) NOT NULL,
    telefon character varying(20),
    email character varying(80),
    ehliyet_no character varying(30)
);


ALTER TABLE public.musteri OWNER TO postgres;

--
-- Name: musteri_musteri_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.musteri_musteri_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.musteri_musteri_id_seq OWNER TO postgres;

--
-- Name: musteri_musteri_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.musteri_musteri_id_seq OWNED BY public.musteri.musteri_id;


--
-- Name: satis; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.satis (
    satis_id integer NOT NULL,
    arac_id integer,
    musteri_id integer,
    calisan_id integer,
    satis_fiyati numeric(10,2),
    satis_tarihi date
);


ALTER TABLE public.satis OWNER TO postgres;

--
-- Name: satis_satis_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.satis_satis_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.satis_satis_id_seq OWNER TO postgres;

--
-- Name: satis_satis_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.satis_satis_id_seq OWNED BY public.satis.satis_id;


--
-- Name: satisodeme; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.satisodeme (
    odeme_id integer NOT NULL,
    satis_id integer,
    miktar numeric(10,2),
    odeme_tarihi date,
    yontem character varying(20)
);


ALTER TABLE public.satisodeme OWNER TO postgres;

--
-- Name: satisodeme_odeme_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.satisodeme_odeme_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.satisodeme_odeme_id_seq OWNER TO postgres;

--
-- Name: satisodeme_odeme_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.satisodeme_odeme_id_seq OWNED BY public.satisodeme.odeme_id;


--
-- Name: sigorta; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.sigorta (
    sigorta_id integer NOT NULL,
    arac_id integer,
    baslangic date,
    bitis date
);


ALTER TABLE public.sigorta OWNER TO postgres;

--
-- Name: sigorta_sigorta_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.sigorta_sigorta_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.sigorta_sigorta_id_seq OWNER TO postgres;

--
-- Name: sigorta_sigorta_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.sigorta_sigorta_id_seq OWNED BY public.sigorta.sigorta_id;


--
-- Name: sube; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.sube (
    sube_id integer NOT NULL,
    ad character varying(50) NOT NULL
);


ALTER TABLE public.sube OWNER TO postgres;

--
-- Name: sube_sube_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.sube_sube_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.sube_sube_id_seq OWNER TO postgres;

--
-- Name: sube_sube_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.sube_sube_id_seq OWNED BY public.sube.sube_id;


--
-- Name: testsurusu; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.testsurusu (
    surus_id integer NOT NULL,
    arac_id integer,
    musteri_id integer,
    tarih date
);


ALTER TABLE public.testsurusu OWNER TO postgres;

--
-- Name: testsurusu_surus_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.testsurusu_surus_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.testsurusu_surus_id_seq OWNER TO postgres;

--
-- Name: testsurusu_surus_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.testsurusu_surus_id_seq OWNED BY public.testsurusu.surus_id;


--
-- Name: arac arac_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.arac ALTER COLUMN arac_id SET DEFAULT nextval('public.arac_arac_id_seq'::regclass);


--
-- Name: aracfoto foto_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.aracfoto ALTER COLUMN foto_id SET DEFAULT nextval('public.aracfoto_foto_id_seq'::regclass);


--
-- Name: bakim bakim_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.bakim ALTER COLUMN bakim_id SET DEFAULT nextval('public.bakim_bakim_id_seq'::regclass);


--
-- Name: calisan calisan_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.calisan ALTER COLUMN calisan_id SET DEFAULT nextval('public.calisan_calisan_id_seq'::regclass);


--
-- Name: kiralama kiralama_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kiralama ALTER COLUMN kiralama_id SET DEFAULT nextval('public.kiralama_kiralama_id_seq'::regclass);


--
-- Name: kiralamaodeme odeme_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kiralamaodeme ALTER COLUMN odeme_id SET DEFAULT nextval('public.kiralamaodeme_odeme_id_seq'::regclass);


--
-- Name: logkayit log_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.logkayit ALTER COLUMN log_id SET DEFAULT nextval('public.logkayit_log_id_seq'::regclass);


--
-- Name: musteri musteri_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.musteri ALTER COLUMN musteri_id SET DEFAULT nextval('public.musteri_musteri_id_seq'::regclass);


--
-- Name: satis satis_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.satis ALTER COLUMN satis_id SET DEFAULT nextval('public.satis_satis_id_seq'::regclass);


--
-- Name: satisodeme odeme_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.satisodeme ALTER COLUMN odeme_id SET DEFAULT nextval('public.satisodeme_odeme_id_seq'::regclass);


--
-- Name: sigorta sigorta_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.sigorta ALTER COLUMN sigorta_id SET DEFAULT nextval('public.sigorta_sigorta_id_seq'::regclass);


--
-- Name: sube sube_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.sube ALTER COLUMN sube_id SET DEFAULT nextval('public.sube_sube_id_seq'::regclass);


--
-- Name: testsurusu surus_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.testsurusu ALTER COLUMN surus_id SET DEFAULT nextval('public.testsurusu_surus_id_seq'::regclass);


--
-- Data for Name: araba; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.araba VALUES
	(4, 'suv'),
	(5, 'sedan'),
	(1, 'sedan');


--
-- Data for Name: arac; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.arac VALUES
	(3, 'scania', '500s', 2017, 150000, 10000.00, 'Müsait', 'Kamyonet', 2000000.00),
	(4, 'togg', 't10x', 2023, 10000, 3500.00, 'Müsait', 'Araba', 2000000.00),
	(2, 'ducati', 'x10', 2023, 1500, 2500.00, 'Müsait', 'Motosiklet', 1500000.00),
	(5, 'audi', 'a5', 2019, 10000, 2749.00, 'Müsait', 'Araba', 3499999.00),
	(1, 'abc', 't10f', 2025, 2500, 5000.00, 'Kirada', 'Araba', 2500000.00);


--
-- Data for Name: aracfoto; Type: TABLE DATA; Schema: public; Owner: postgres
--



--
-- Data for Name: bakim; Type: TABLE DATA; Schema: public; Owner: postgres
--



--
-- Data for Name: calisan; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.calisan VALUES
	(1, 1, 'mehmet yıldırım', 'pazarlama', 25000.00, '05425698798'),
	(2, 1, 'mehmet yıldırım', 'pazarlam', 2500.00, '05425698798');


--
-- Data for Name: kamyonet; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.kamyonet VALUES
	(3, 4);


--
-- Data for Name: kiralama; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.kiralama VALUES
	(2, 4, 2, 1, '2025-12-17', '2025-12-28', 38500.00, 'Tamamlandı', 'Teslim Edildi'),
	(1, 2, 2, 1, '2025-12-16', '2025-12-17', 2500.00, 'Tamamlandı', 'Teslim Edildi'),
	(3, 1, 2, 1, '2025-12-23', '2025-12-24', 5000.00, 'Aktif', 'Teslim Edilmedi');


--
-- Data for Name: kiralamaodeme; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.kiralamaodeme VALUES
	(1, 2, 10000.00, '2026-01-01', 'Nakit'),
	(2, 2, 28500.00, '2025-12-17', 'Nakit'),
	(3, 1, 2000.00, '2025-12-17', 'Nakit'),
	(4, 1, 500.00, '2025-12-23', 'Nakit');


--
-- Data for Name: logkayit; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.logkayit VALUES
	(1, 'Yeni araç eklendi: togg t10f', '2025-12-16 19:40:52.660279', NULL),
	(2, 'Yeni araç eklendi: ducati x10', '2025-12-16 19:41:39.263061', NULL),
	(3, 'Yeni araç eklendi: scania 500s', '2025-12-16 19:42:28.923501', NULL),
	(4, 'Araç kiralandı: 2', '2025-12-16 19:48:39.194567', NULL),
	(5, 'Kiralama', '2025-12-16 19:48:39.264779', 'Araç ID 2, Müşteri ID 2 tarafından kiralandı'),
	(6, 'Yeni araç eklendi: togg t10x', '2025-12-17 20:38:57.707985', NULL),
	(7, 'Araç kiralandı: 4', '2025-12-17 20:39:45.968719', NULL),
	(8, 'Kiralama', '2025-12-17 20:39:46.071643', 'Araç ID 4, Müşteri ID 2 tarafından kiralandı'),
	(9, 'Kiralama Ödeme', '2025-12-17 20:40:16.051373', 'Kiralama ID 2 için 10000 ₺ ödeme alındı'),
	(10, 'Kiralama Ödeme', '2025-12-17 20:40:37.620519', 'Kiralama ID 2 için 28500 ₺ ödeme alındı'),
	(11, 'Teslim', '2025-12-17 20:40:50.899403', 'Kiralama ID 2 teslim edildi'),
	(12, 'Kiralama Ödeme', '2025-12-17 20:41:49.30099', 'Kiralama ID 1 için 2000 ₺ ödeme alındı'),
	(13, 'Kiralama Ödeme', '2025-12-23 08:51:26.164357', 'Kiralama ID 1 için 500 ₺ ödeme alındı'),
	(14, 'Kiralama süresi bitti: 2', '2025-12-23 08:51:26.17827', NULL),
	(15, 'Kiralama süresi bitti: 2', '2025-12-23 08:51:42.450314', NULL),
	(16, 'Teslim', '2025-12-23 08:51:42.452477', 'Kiralama ID 1 teslim edildi'),
	(17, 'Yeni araç eklendi: audi a5', '2025-12-23 09:03:15.957816', NULL),
	(18, 'Araç kiralandı: 1', '2025-12-23 09:15:52.961136', NULL),
	(19, 'Kiralama', '2025-12-23 09:15:53.056873', 'Araç ID 1, Müşteri ID 2 tarafından kiralandı');


--
-- Data for Name: motosiklet; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.motosiklet VALUES
	(2, 250);


--
-- Data for Name: musteri; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.musteri VALUES
	(2, 'ahmet yılmaz', '05648549510', 'ahmetylmz@gmail.com', 'b5674903'),
	(1, 'Ali Selman Erkan', '5425245754', 'aliselmanerkan54@gmail.com', 'b23121010');


--
-- Data for Name: satis; Type: TABLE DATA; Schema: public; Owner: postgres
--



--
-- Data for Name: satisodeme; Type: TABLE DATA; Schema: public; Owner: postgres
--



--
-- Data for Name: sigorta; Type: TABLE DATA; Schema: public; Owner: postgres
--



--
-- Data for Name: sube; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.sube VALUES
	(1, 'kocaeli');


--
-- Data for Name: testsurusu; Type: TABLE DATA; Schema: public; Owner: postgres
--



--
-- Name: arac_arac_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.arac_arac_id_seq', 5, true);


--
-- Name: aracfoto_foto_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.aracfoto_foto_id_seq', 1, false);


--
-- Name: bakim_bakim_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.bakim_bakim_id_seq', 1, false);


--
-- Name: calisan_calisan_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.calisan_calisan_id_seq', 2, true);


--
-- Name: kiralama_kiralama_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.kiralama_kiralama_id_seq', 3, true);


--
-- Name: kiralamaodeme_odeme_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.kiralamaodeme_odeme_id_seq', 4, true);


--
-- Name: logkayit_log_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.logkayit_log_id_seq', 19, true);


--
-- Name: musteri_musteri_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.musteri_musteri_id_seq', 2, true);


--
-- Name: satis_satis_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.satis_satis_id_seq', 1, false);


--
-- Name: satisodeme_odeme_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.satisodeme_odeme_id_seq', 1, false);


--
-- Name: sigorta_sigorta_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.sigorta_sigorta_id_seq', 1, false);


--
-- Name: sube_sube_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.sube_sube_id_seq', 2, true);


--
-- Name: testsurusu_surus_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.testsurusu_surus_id_seq', 1, false);


--
-- Name: araba araba_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.araba
    ADD CONSTRAINT araba_pkey PRIMARY KEY (arac_id);


--
-- Name: arac arac_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.arac
    ADD CONSTRAINT arac_pkey PRIMARY KEY (arac_id);


--
-- Name: aracfoto aracfoto_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.aracfoto
    ADD CONSTRAINT aracfoto_pkey PRIMARY KEY (foto_id);


--
-- Name: bakim bakim_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.bakim
    ADD CONSTRAINT bakim_pkey PRIMARY KEY (bakim_id);


--
-- Name: calisan calisan_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.calisan
    ADD CONSTRAINT calisan_pkey PRIMARY KEY (calisan_id);


--
-- Name: kamyonet kamyonet_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kamyonet
    ADD CONSTRAINT kamyonet_pkey PRIMARY KEY (arac_id);


--
-- Name: kiralama kiralama_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kiralama
    ADD CONSTRAINT kiralama_pkey PRIMARY KEY (kiralama_id);


--
-- Name: kiralamaodeme kiralamaodeme_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kiralamaodeme
    ADD CONSTRAINT kiralamaodeme_pkey PRIMARY KEY (odeme_id);


--
-- Name: logkayit logkayit_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.logkayit
    ADD CONSTRAINT logkayit_pkey PRIMARY KEY (log_id);


--
-- Name: motosiklet motosiklet_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.motosiklet
    ADD CONSTRAINT motosiklet_pkey PRIMARY KEY (arac_id);


--
-- Name: musteri musteri_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.musteri
    ADD CONSTRAINT musteri_pkey PRIMARY KEY (musteri_id);


--
-- Name: satis satis_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.satis
    ADD CONSTRAINT satis_pkey PRIMARY KEY (satis_id);


--
-- Name: satisodeme satisodeme_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.satisodeme
    ADD CONSTRAINT satisodeme_pkey PRIMARY KEY (odeme_id);


--
-- Name: sigorta sigorta_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.sigorta
    ADD CONSTRAINT sigorta_pkey PRIMARY KEY (sigorta_id);


--
-- Name: sube sube_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.sube
    ADD CONSTRAINT sube_pkey PRIMARY KEY (sube_id);


--
-- Name: testsurusu testsurusu_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.testsurusu
    ADD CONSTRAINT testsurusu_pkey PRIMARY KEY (surus_id);


--
-- Name: kiralama trg_kiralama; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_kiralama AFTER INSERT ON public.kiralama FOR EACH ROW EXECUTE FUNCTION public.arac_kiraya_verildi();


--
-- Name: kiralama trg_kiralama_bitti; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_kiralama_bitti AFTER UPDATE ON public.kiralama FOR EACH ROW EXECUTE FUNCTION public.kiralama_bitti();


--
-- Name: satis trg_satis; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_satis AFTER INSERT ON public.satis FOR EACH ROW EXECUTE FUNCTION public.arac_satildi();


--
-- Name: arac trg_yeni_arac; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_yeni_arac AFTER INSERT ON public.arac FOR EACH ROW EXECUTE FUNCTION public.log_yeni_arac();


--
-- Name: araba araba_arac_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.araba
    ADD CONSTRAINT araba_arac_id_fkey FOREIGN KEY (arac_id) REFERENCES public.arac(arac_id);


--
-- Name: aracfoto aracfoto_arac_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.aracfoto
    ADD CONSTRAINT aracfoto_arac_id_fkey FOREIGN KEY (arac_id) REFERENCES public.arac(arac_id);


--
-- Name: bakim bakim_arac_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.bakim
    ADD CONSTRAINT bakim_arac_id_fkey FOREIGN KEY (arac_id) REFERENCES public.arac(arac_id);


--
-- Name: calisan calisan_sube_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.calisan
    ADD CONSTRAINT calisan_sube_id_fkey FOREIGN KEY (sube_id) REFERENCES public.sube(sube_id);


--
-- Name: kamyonet kamyonet_arac_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kamyonet
    ADD CONSTRAINT kamyonet_arac_id_fkey FOREIGN KEY (arac_id) REFERENCES public.arac(arac_id);


--
-- Name: kiralama kiralama_arac_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kiralama
    ADD CONSTRAINT kiralama_arac_id_fkey FOREIGN KEY (arac_id) REFERENCES public.arac(arac_id);


--
-- Name: kiralama kiralama_calisan_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kiralama
    ADD CONSTRAINT kiralama_calisan_id_fkey FOREIGN KEY (calisan_id) REFERENCES public.calisan(calisan_id);


--
-- Name: kiralama kiralama_musteri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kiralama
    ADD CONSTRAINT kiralama_musteri_id_fkey FOREIGN KEY (musteri_id) REFERENCES public.musteri(musteri_id);


--
-- Name: kiralamaodeme kiralamaodeme_kiralama_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kiralamaodeme
    ADD CONSTRAINT kiralamaodeme_kiralama_id_fkey FOREIGN KEY (kiralama_id) REFERENCES public.kiralama(kiralama_id);


--
-- Name: motosiklet motosiklet_arac_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.motosiklet
    ADD CONSTRAINT motosiklet_arac_id_fkey FOREIGN KEY (arac_id) REFERENCES public.arac(arac_id);


--
-- Name: satis satis_arac_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.satis
    ADD CONSTRAINT satis_arac_id_fkey FOREIGN KEY (arac_id) REFERENCES public.arac(arac_id);


--
-- Name: satis satis_calisan_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.satis
    ADD CONSTRAINT satis_calisan_id_fkey FOREIGN KEY (calisan_id) REFERENCES public.calisan(calisan_id);


--
-- Name: satis satis_musteri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.satis
    ADD CONSTRAINT satis_musteri_id_fkey FOREIGN KEY (musteri_id) REFERENCES public.musteri(musteri_id);


--
-- Name: satisodeme satisodeme_satis_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.satisodeme
    ADD CONSTRAINT satisodeme_satis_id_fkey FOREIGN KEY (satis_id) REFERENCES public.satis(satis_id);


--
-- Name: sigorta sigorta_arac_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.sigorta
    ADD CONSTRAINT sigorta_arac_id_fkey FOREIGN KEY (arac_id) REFERENCES public.arac(arac_id);


--
-- Name: testsurusu testsurusu_arac_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.testsurusu
    ADD CONSTRAINT testsurusu_arac_id_fkey FOREIGN KEY (arac_id) REFERENCES public.arac(arac_id);


--
-- Name: testsurusu testsurusu_musteri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.testsurusu
    ADD CONSTRAINT testsurusu_musteri_id_fkey FOREIGN KEY (musteri_id) REFERENCES public.musteri(musteri_id);


--
-- Name: SCHEMA public; Type: ACL; Schema: -; Owner: postgres
--

REVOKE USAGE ON SCHEMA public FROM PUBLIC;
GRANT ALL ON SCHEMA public TO PUBLIC;


--
-- PostgreSQL database dump complete
--

\unrestrict cFPhgiS8AZRLUYGyoegUQ1NVBgxzLROn8WJe1PuIiAcYeSmzBjTD6cvK224c7O7

