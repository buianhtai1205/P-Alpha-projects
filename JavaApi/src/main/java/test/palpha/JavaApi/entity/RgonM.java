package test.palpha.JavaApi.entity;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;

@Entity
@Table(name = "RGON_M")
@Builder
@NoArgsConstructor
@AllArgsConstructor
@Getter
@Setter
public class RgonM {
    @Id
    @Column(name = "RGON_CD")
    private Integer rgonCd;

    @Column(name = "RGON_NM")
    private String rgonNm;

    @Column(name = "DELETE_FLG")
    private String deleteFlg;

    @Column(name = "RGON_USE_TYP")
    private String rgonUseTyp;

    @Column(name = "DISP_ORDER")
    private Integer dispOrder;
}
