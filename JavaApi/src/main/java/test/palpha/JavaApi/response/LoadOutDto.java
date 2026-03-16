package test.palpha.JavaApi.response;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;
import test.palpha.JavaApi.common.dto.CommonResultDto;
import test.palpha.JavaApi.dto.RgonInfoDto;

import java.util.List;

@Getter
@Setter
@Builder
@AllArgsConstructor
@NoArgsConstructor
public class LoadOutDto extends CommonResultDto {

    private List<RgonInfoDto> rgonInfoDto;

    private String refSelectHTML;
}
