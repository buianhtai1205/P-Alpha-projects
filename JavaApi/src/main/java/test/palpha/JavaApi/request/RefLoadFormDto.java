package test.palpha.JavaApi.request;

import lombok.Builder;
import lombok.Getter;
import lombok.Setter;
import test.palpha.JavaApi.common.dto.CommonScreenInDto;

@Getter
@Setter
@Builder
public class RefLoadFormDto extends CommonScreenInDto {

    private Integer kindRef;
}
