package test.palpha.JavaApi.repository;

import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;
import org.springframework.stereotype.Repository;
import test.palpha.JavaApi.dto.RgonInfoDto;
import test.palpha.JavaApi.entity.RgonM;

import java.util.List;

@Repository
public interface RegionRepository extends JpaRepository<RgonM, Integer> {

    @Query("""
        SELECT new test.palpha.JavaApi.dto.RgonInfoDto(
            r.rgonCd,
            r.rgonNm
        )
        FROM RgonM r
        WHERE r.deleteFlg = '0'
          AND r.rgonUseTyp = '1'
        ORDER BY r.dispOrder
    """)
    List<RgonInfoDto> getRgonInfList();

}
