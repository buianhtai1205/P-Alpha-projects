package test.palpha.JavaApi.controller;

import lombok.AllArgsConstructor;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;
import test.palpha.JavaApi.common.dto.ApiResponseDto;
import test.palpha.JavaApi.request.RefLoadFormDto;
import test.palpha.JavaApi.response.LoadOutDto;
import test.palpha.JavaApi.service.RefSelectService;

@RestController
@RequestMapping("/purchase/event_entry/event_info/ajax")
@AllArgsConstructor
public class RefSelectRestController {

    private final RefSelectService refSelectService;

    @PostMapping("/ref_select_load")
    public ApiResponseDto<LoadOutDto> load(@RequestBody RefLoadFormDto form) {
        return ApiResponseDto.success(refSelectService.load(form));
    }
}
