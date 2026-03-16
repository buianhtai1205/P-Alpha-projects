package test.palpha.JavaApi.service.impl;

import lombok.AllArgsConstructor;
import org.springframework.stereotype.Service;
import test.palpha.JavaApi.dto.RgonInfoDto;
import test.palpha.JavaApi.repository.RegionRepository;
import test.palpha.JavaApi.request.RefLoadFormDto;
import test.palpha.JavaApi.response.LoadOutDto;
import test.palpha.JavaApi.service.RefSelectService;

import java.util.List;

@Service
@AllArgsConstructor
public class RefSelectServiceImpl implements RefSelectService {

    private final RegionRepository regionRepository;

    public LoadOutDto load(RefLoadFormDto form) {

        List<RgonInfoDto> regionList = regionRepository.getRgonInfList();

        return LoadOutDto.builder()
                .rgonInfoDto(regionList)
                .refSelectHTML("")
                .build();
    }
}
